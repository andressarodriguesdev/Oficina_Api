using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OficinaMecanica.Api.Services;
using OficinaMecanica.Domain.Entities;
using OficinaMecanica.Infrastructure.Data;
using Xunit;

namespace OficinaMecanica.Tests;

/// <summary>
/// Cadastro público: quem se cadastra sozinho é mecânico (nunca Admin) e,
/// ao confirmar o e-mail, ganha um cadastro de mecânico para trabalhar na hora.
/// </summary>
public class CadastroUsuarioApiTests : IDisposable
{
    private const string CodigoConhecido = "123456";

    private readonly ApiFactory _factory = new();
    private SeedIds Ids => _factory.Ids;

    public void Dispose() => _factory.Dispose();

    private T ComBanco<T>(Func<OficinaDbContext, T> acao)
    {
        using var scope = _factory.Services.CreateScope();
        return acao(scope.ServiceProvider.GetRequiredService<OficinaDbContext>());
    }

    private Usuario ObterUsuario(string email) =>
        ComBanco(db => db.Usuario.AsNoTracking().Single(u => u.Email == email));

    private async Task<string> CadastrarAsync(string email, string nome = "Novo Mecanico")
    {
        var resposta = await _factory.CreateClient().PostAsJsonAsync(
            "/api/Auth/register",
            new { nome, email, senha = "senha-segura-123" });

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);

        var corpo = await resposta.Content.ReadFromJsonAsync<Dictionary<string, object>>();
        return corpo!["verificationToken"].ToString()!;
    }

    /// <summary>O código real só vai por e-mail: o teste troca por um código conhecido.</summary>
    private async Task<HttpResponseMessage> ConfirmarEmailAsync(string email, string token)
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<OficinaDbContext>();
            var hash = scope.ServiceProvider.GetRequiredService<TwoFactorService>().GerarHash(CodigoConhecido);

            var usuario = await db.Usuario.SingleAsync(u => u.Email == email);
            usuario.EmailVerificationCodeHash = hash;
            await db.SaveChangesAsync();
        }

        return await _factory.CreateClient().PostAsJsonAsync(
            "/api/Auth/register/verify",
            new { twoFactorToken = token, code = CodigoConhecido });
    }

    [Fact]
    public async Task Cadastro_ComAdminExistente_EntraComoMecanico()
    {
        await CadastrarAsync("novo@teste.com");

        var usuario = ObterUsuario("novo@teste.com");

        Assert.Equal(PerfilAcesso.Mecanico, usuario.Perfil);
        // Sem e-mail confirmado ainda não aparece na lista de mecânicos da oficina
        Assert.Null(usuario.MecanicoId);
    }

    [Fact]
    public async Task ConfirmarEmail_CriaMecanicoNaOficina_EJaPodeTrabalhar()
    {
        var token = await CadastrarAsync("novo@teste.com", "Rafael Monteiro");

        var confirmacao = await ConfirmarEmailAsync("novo@teste.com", token);
        Assert.Equal(HttpStatusCode.OK, confirmacao.StatusCode);

        var usuario = ObterUsuario("novo@teste.com");
        Assert.NotNull(usuario.MecanicoId);

        var mecanico = ComBanco(db => db.Mecanicos.AsNoTracking().Single(m => m.Id == usuario.MecanicoId));
        Assert.Equal("Rafael Monteiro", mecanico.Nome);
        Assert.Equal(Ids.OficinaId, mecanico.OficinaId);
        Assert.True(mecanico.Ativo);

        var cliente = _factory.ClienteAutenticado(usuario.Id, PerfilUsuario.Mecanico);

        Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/ordens-servico")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/clientes")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/oficinas/minha-oficina")).StatusCode);
    }

    [Fact]
    public async Task MecanicoDoCadastro_NaoTemAcessoDeAdmin_MesmoAlegandoNoToken()
    {
        var token = await CadastrarAsync("novo@teste.com");
        await ConfirmarEmailAsync("novo@teste.com", token);
        var usuario = ObterUsuario("novo@teste.com");

        // O perfil vem do banco a cada requisição, não do que o token alega
        var cliente = _factory.ClienteAutenticado(usuario.Id, PerfilUsuario.Admin);

        Assert.Equal(HttpStatusCode.Forbidden, (await cliente.GetAsync("/api/financeiro")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await cliente.GetAsync("/api/auditoria")).StatusCode);
    }

    [Fact]
    public async Task Cadastro_SemNenhumAdmin_PrimeiroUsuarioViraAdmin()
    {
        ComBanco(db =>
        {
            db.Usuario.Single(u => u.Id == Ids.AdminUserId).Perfil = PerfilAcesso.Mecanico;
            return db.SaveChanges();
        });

        await CadastrarAsync("primeiro@teste.com");

        Assert.Equal(PerfilAcesso.Admin, ObterUsuario("primeiro@teste.com").Perfil);
    }

    [Fact]
    public async Task Cadastro_EmailDuplicado_RetornaMensagemNoFormatoPadrao()
    {
        var resposta = await _factory.CreateClient().PostAsJsonAsync(
            "/api/Auth/register",
            new { nome = "Repetido", email = "admin@teste.com", senha = "senha-segura-123" });

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);

        var corpo = await resposta.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        Assert.Equal("Já existe um usuário cadastrado com este e-mail.", corpo!["mensagem"]);
    }
}
