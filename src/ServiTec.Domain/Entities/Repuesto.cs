using ServiTec.Domain.Exceptions;

namespace ServiTec.Domain.Entities;

public class Repuesto
{
    protected Repuesto()
    {
        Codigo = string.Empty;
        Nombre = string.Empty;
    }

    public Repuesto(string codigo, string nombre, decimal precioUnitario, int stockActual, int stockMinimo = 2)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ReglaNegocioException("El código del repuesto es obligatorio.");
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ReglaNegocioException("El nombre del repuesto es obligatorio.");
        if (precioUnitario < 0)
            throw new ReglaNegocioException("El precio unitario no puede ser negativo.");
        if (stockActual < 0)
            throw new ReglaNegocioException("El stock inicial no puede ser negativo.");
        if (stockMinimo < 0)
            throw new ReglaNegocioException("El stock mínimo no puede ser negativo.");

        Codigo = codigo.Trim().ToUpperInvariant();
        Nombre = nombre.Trim();
        PrecioUnitario = precioUnitario;
        StockActual = stockActual;
        StockMinimo = stockMinimo;
    }

    public int Id { get; private set; }
    public string Codigo { get; private set; }
    public string Nombre { get; private set; }
    public decimal PrecioUnitario { get; private set; }
    public int StockActual { get; private set; }
    public int StockMinimo { get; private set; }

    public void DescontarStock(int cantidad)
    {
        if (cantidad <= 0)
            throw new ReglaNegocioException("La cantidad a descontar debe ser mayor que cero.");
        if (StockActual < cantidad)
            throw new ReglaNegocioException(
                $"Stock insuficiente para '{Nombre}'. Disponible: {StockActual}, solicitado: {cantidad}.");

        StockActual -= cantidad;
    }

    public void ReponerStock(int cantidad)
    {
        if (cantidad <= 0)
            throw new ReglaNegocioException("La cantidad a reponer debe ser mayor que cero.");

        StockActual += cantidad;
    }
}
