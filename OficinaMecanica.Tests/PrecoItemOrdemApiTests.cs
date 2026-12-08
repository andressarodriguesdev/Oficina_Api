using System.Net.Http.Json;
using OficinaMecanica.Application.DTOs;
using OficinaMecanica.Domain.Entities;
using Xunit;

namespace OficinaMecanica.Tests;

/// <summary>O preço de uma peça na OS vem do cadastro da peça, nunca da tela.</summary>
public class PrecoItemOrdemApiTests : IDisposable
{
    // Preço de venda da peça semeada em TestSeed
    private const decimal PrecoVendaPeca = 60m;

    private readonly ApiFactory _factory = new();
    private SeedIds Ids => _factory.Ids;

    public void Dispose() => _factory.Dispose();

    private HttpClient Admin() => _factory.ClienteAutenticado(Ids.AdminUserId, PerfilUsuario.Admin);

    private static async Task<List<OrdemServicoItemDto>> ItensAsync(HttpClient cliente, Guid osId)
    {
        var os = await cliente.GetFromJsonAsync<OrdemServicoResponseDto>($"/api/ordens-servico/{osId}");
        return os!.Itens;
    }

    [Fact]
    public async Task AdicionarEEditarItemDePeca_IgnoraValorUnitarioEnviado()
    {
        var admin = Admin();
        var osId = Ids.OsParaAdminEditarId;
        var antes = (await ItensAsync(admin, osId)).Select(i => i.Id).ToHashSet();

        var adicionar = await admin.PostAsJsonAsync(
            $"/api/ordens-servico/{osId}/itens",
            new { pecaId = Ids.PecaId, descricao = "Filtro", quantidade = 1, valorUnitario = 1m });
        Assert.True(adicionar.IsSuccessStatusCode, $"adicionar: {(int)adicionar.StatusCode}");

        var novo = (await ItensAsync(admin, osId)).Single(i => !antes.Contains(i.Id));
        Assert.Equal(PrecoVendaPeca, novo.ValorUnitario);

        var editar = await admin.PutAsJsonAsync(
            $"/api/ordens-servico/{osId}/itens/{novo.Id}",
            new { pecaId = Ids.PecaId, descricao = "Filtro", quantidade = 2, valorUnitario = 999m });
        Assert.True(editar.IsSuccessStatusCode, $"editar: {(int)editar.StatusCode}");

        var editado = (await ItensAsync(admin, osId)).Single(i => i.Id == novo.Id);
        Assert.Equal(2, editado.Quantidade);
        Assert.Equal(PrecoVendaPeca, editado.ValorUnitario);
    }
}
