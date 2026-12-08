using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OficinaMecanica.Domain.Entities;
using OficinaMecanica.Infrastructure.Data;
using Xunit;

namespace OficinaMecanica.Tests;

/// <summary>
/// Login com 2FA quando o envio do e-mail falha (nos testes o Resend sempre falha):
/// nunca erro 500; em produção, mensagem clara e desafio desfeito.
/// </summary>
public class LoginDoisFatoresApiTests
{
    private const string Senha = "senha-segura-123";

    private sealed class ApiFactoryProducao : ApiFactory
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.UseEnvironment("Production");
        }
    }

    private static void AtivarDoisFatores(ApiFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<OficinaDbContext>();

        var admin = db.Usuario.Single(u => u.Id == factory.Ids.AdminUserId);
        admin.SenhaHash = new PasswordHasher<Usuario>().HashPassword(admin, Senha);
        admin.TwoFactorEnabled = true;
        db.SaveChanges();
    }

    private static Usuario ObterAdmin(ApiFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<OficinaDbContext>()
            .Usuario.AsNoTracking().Single(u => u.Id == factory.Ids.AdminUserId);
    }

    private static Task<HttpResponseMessage> LoginAsync(ApiFactory factory) =>
        factory.CreateClient().PostAsJsonAsync(
            "/api/Auth/login",
            new { email = "admin@teste.com", senha = Senha });

    [Fact]
    public async Task EmailFalhou_EmDesenvolvimento_SegueParaODesafio()
    {
        using var factory = new ApiFactory();
        AtivarDoisFatores(factory);

        var resposta = await LoginAsync(factory);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.NotNull(ObterAdmin(factory).TwoFactorToken);
    }

    [Fact]
    public async Task EmailFalhou_EmProducao_Retorna503ComMensagem_EDesfazODesafio()
    {
        using var factory = new ApiFactoryProducao();
        AtivarDoisFatores(factory);

        var resposta = await LoginAsync(factory);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, resposta.StatusCode);

        var corpo = await resposta.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        Assert.Equal(
            "Não foi possível enviar o código de verificação agora. Tente novamente em instantes.",
            corpo!["mensagem"]);

        var admin = ObterAdmin(factory);
        Assert.Null(admin.TwoFactorToken);
        Assert.Null(admin.TwoFactorCodeHash);
    }
}
