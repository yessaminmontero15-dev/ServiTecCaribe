namespace ServiTec.Domain.Exceptions;

/// <summary>
/// Excepción lanzada cuando una operación infringe una invariante o regla del dominio.
/// </summary>
public sealed class ReglaNegocioException : Exception
{
    public ReglaNegocioException(string mensaje) : base(mensaje)
    {
    }
}
