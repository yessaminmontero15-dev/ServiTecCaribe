using ServiTec.Domain.Exceptions;

namespace ServiTec.Domain.Entities;

public class OrdenRepuesto
{
    protected OrdenRepuesto()
    {
    }

    public OrdenRepuesto(int ordenTrabajoId, Repuesto repuesto, int cantidad)
    {
        ArgumentNullException.ThrowIfNull(repuesto);
        if (cantidad <= 0)
            throw new ReglaNegocioException("La cantidad de repuesto utilizada debe ser mayor que cero.");

        OrdenTrabajoId = ordenTrabajoId;
        RepuestoId = repuesto.Id;
        Repuesto = repuesto;
        Cantidad = cantidad;
        PrecioUnitarioAplicado = repuesto.PrecioUnitario;
    }

    public int Id { get; private set; }
    public int OrdenTrabajoId { get; private set; }
    public OrdenTrabajo? OrdenTrabajo { get; private set; }
    public int RepuestoId { get; private set; }
    public Repuesto? Repuesto { get; private set; }
    public int Cantidad { get; private set; }
    public decimal PrecioUnitarioAplicado { get; private set; }

    public decimal Subtotal => Cantidad * PrecioUnitarioAplicado;
}
