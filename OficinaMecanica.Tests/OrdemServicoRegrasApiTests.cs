using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OficinaMecanica.Domain.Entities;
using OficinaMecanica.Infrastructure.Data;
using Xunit;

namespace OficinaMecanica.Tests;

/// <summary>Regras de status da OS: respostas 400 legíveis e estoque consistente.</summary>
public class OrdemServicoRegrasApiTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private SeedIds Ids => _factory.Ids;

    public void Dispose() => _factory.Dispose();

    private HttpClient Admin() => _factory.ClienteAutenticado(Ids.AdminUserId, PerfilUsuario.Admin);

    private async Task<int> EstoqueDaPecaAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<OficinaDbContext>();

        return await db.Pecas.AsNoTracking()
            .Where(p => p.Id == Ids.PecaId)
            .Select(p => p.QuantidadeEstoque)
            .SingleAsync();
    }

    private static async Task<string?> MensagemAsync(HttpResponseMessage resposta)
    {
        var corpo = await resposta.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        return corpo?.GetValueOrDefault("mensagem");
    }

    private async Task ConcluirAsync(HttpClient admin, Guid osId)
    {
        foreach (var acao in new[] { "enviar-aprovacao", "aprovar", "concluir" })
        {
            var r = await admin.PostAsync($"/api/ordens-servico/{osId}/{acao}", null);
            Assert.True(r.IsSuccessStatusCode, $"{acao}: {(int)r.StatusCode}");
        }
    }

    [Fact]
    public async Task TransicaoDeStatusInvalida_Retorna400ComMensagem_NaoErro500()
    {
        // OS aberta não pode ser aprovada sem antes ir para aprovação
        var resposta = await Admin().PostAsync(
            $"/api/ordens-servico/{Ids.OsParaAdminEditarId}/aprovar", null);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal(
            "Somente ordens aguardando aprovação ou reabertas podem ser aprovadas.",
            await MensagemAsync(resposta));
    }

    [Fact]
    public async Task AdicionarItem_EmOsConcluida_Retorna400_ENaoInflaEstoqueAoReabrir()
    {
        var admin = Admin();
        var osId = Ids.OsParaAdminEditarId;
        var estoqueInicial = await EstoqueDaPecaAsync();

        await ConcluirAsync(admin, osId);

        var adicionar = await admin.PostAsJsonAsync(
            $"/api/ordens-servico/{osId}/itens",
            new { pecaId = Ids.PecaId, descricao = "Filtro", quantidade = 3, valorUnitario = 60m });

        Assert.Equal(HttpStatusCode.BadRequest, adicionar.StatusCode);
        Assert.Equal(
            "Somente ordens abertas podem receber novos itens.",
            await MensagemAsync(adicionar));

        var reabrir = await admin.PostAsJsonAsync(
            $"/api/ordens-servico/{osId}/reabrir",
            new { motivo = "Cliente voltou" });

        Assert.True(reabrir.IsSuccessStatusCode);
        Assert.Equal(estoqueInicial, await EstoqueDaPecaAsync());
    }
}
