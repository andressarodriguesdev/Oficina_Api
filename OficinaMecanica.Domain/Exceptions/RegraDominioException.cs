namespace OficinaMecanica.Domain.Exceptions;

/// <summary>
/// Regra de negócio violada dentro de uma entidade (ex.: transição de status inválida).
/// A API devolve 400 com a mensagem, em vez de tratar como erro interno.
/// </summary>
public class RegraDominioException : Exception
{
    public RegraDominioException(string message)
        : base(message)
    {
    }
}
