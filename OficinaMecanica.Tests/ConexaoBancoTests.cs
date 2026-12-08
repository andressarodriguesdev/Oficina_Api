using Npgsql;
using OficinaMecanica.Api.Configurations;
using Xunit;

namespace OficinaMecanica.Tests;

public class ConexaoBancoTests
{
    [Fact]
    public void UrlDoRender_ViraConexaoNpgsql()
    {
        var conexao = ConexaoBanco.Normalizar(
            "postgresql://oficina:s%40nha:x@dpg-abc-a/oficina_db");

        var b = new NpgsqlConnectionStringBuilder(conexao);
        Assert.Equal("dpg-abc-a", b.Host);
        Assert.Equal(5432, b.Port);
        Assert.Equal("oficina_db", b.Database);
        Assert.Equal("oficina", b.Username);
        Assert.Equal("s@nha:x", b.Password);
    }

    [Fact]
    public void UrlComPortaESslMode_RespeitaOsDois()
    {
        var b = new NpgsqlConnectionStringBuilder(ConexaoBanco.Normalizar(
            "postgres://u:p@host.render.com:6543/db?sslmode=require"));

        Assert.Equal(6543, b.Port);
        Assert.Equal(SslMode.Require, b.SslMode);
    }

    [Fact]
    public void ConexaoNoFormatoNpgsql_FicaComoEsta()
    {
        const string conexao = "Host=localhost;Database=oficina;Username=postgres;Password=x";
        Assert.Equal(conexao, ConexaoBanco.Normalizar(conexao));
    }
}
