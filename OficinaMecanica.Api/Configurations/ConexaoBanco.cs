using Npgsql;

namespace OficinaMecanica.Api.Configurations;

/// <summary>
/// Aceita a conexão do Postgres nos dois formatos: o do Npgsql
/// ("Host=...;Database=...") e a URL que o Render e outros provedores
/// fornecem ("postgresql://usuario:senha@host:5432/banco").
/// </summary>
public static class ConexaoBanco
{
    public static string Normalizar(string valor)
    {
        if (!valor.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
            !valor.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
            return valor;

        var uri = new Uri(valor);
        var credenciais = uri.UserInfo.Split(':', 2);

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
            Username = Uri.UnescapeDataString(credenciais[0]),
            Password = credenciais.Length > 1
                ? Uri.UnescapeDataString(credenciais[1])
                : null,
        };

        // A URL externa do Render exige SSL (?sslmode=require)
        foreach (var parte in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var chaveValor = parte.Split('=', 2);

            if (chaveValor.Length == 2 &&
                chaveValor[0].Equals("sslmode", StringComparison.OrdinalIgnoreCase) &&
                Enum.TryParse<SslMode>(Uri.UnescapeDataString(chaveValor[1]), true, out var sslMode))
            {
                builder.SslMode = sslMode;
            }
        }

        return builder.ConnectionString;
    }
}
