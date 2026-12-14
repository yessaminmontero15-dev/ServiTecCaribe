using ServiTec.Domain.Enums;
using ServiTec.Domain.Exceptions;
using ServiTec.Domain.Interfaces;

namespace ServiTec.Domain.Entities;

public class AireAcondicionado : Equipo, ITrasladableAlTaller
{
    protected AireAcondicionado()
    {
    }

    public AireAcondicionado(
        int hotelId,
        string numeroSerie,
        string marca,
        string ubicacionHotel,
        DateTime fechaInstalacion,
        int capacidadBtu)
        : base(hotelId, numeroSerie, marca, ubicacionHotel, fechaInstalacion)
    {
        if (capacidadBtu <= 0)
            throw new ReglaNegocioException("La capacidad en BTU debe ser mayor que cero.");

        CapacidadBtu = capacidadBtu;
        UbicacionOperativa = UbicacionOperativaEquipo.EnHotel;
    }

    public int CapacidadBtu { get; private set; }
    public UbicacionOperativaEquipo UbicacionOperativa { get; private set; }
    public string? MotivoTrasladoActual { get; private set; }

    public override string TipoEquipoNombre => "Aire Acondicionado";

    public override DateTime CalcularProximoMantenimiento(DateTime fechaReferencia)
        => fechaReferencia.Date.AddMonths(3);

    public override string ObtenerEspecificacionTecnica()
        => $"{base.ObtenerEspecificacionTecnica()} · {CapacidadBtu:N0} BTU";

    public void TrasladarAlTaller(string motivo)
    {
        if (UbicacionOperativa == UbicacionOperativaEquipo.EnTaller)
            throw new ReglaNegocioException("El aire acondicionado ya se encuentra en el taller.");
        if (string.IsNullOrWhiteSpace(motivo))
            throw new ReglaNegocioException("Debe indicar el motivo del traslado al taller.");

        UbicacionOperativa = UbicacionOperativaEquipo.EnTaller;
        MotivoTrasladoActual = motivo.Trim();
    }

    public void RetornarAlHotel()
    {
        if (UbicacionOperativa == UbicacionOperativaEquipo.EnHotel)
            throw new ReglaNegocioException("El aire acondicionado ya se encuentra en el hotel.");

        UbicacionOperativa = UbicacionOperativaEquipo.EnHotel;
        MotivoTrasladoActual = null;
    }
}
