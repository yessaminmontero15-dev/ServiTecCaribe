using ServiTec.Domain.Exceptions;

namespace ServiTec.Domain.Entities;

public class PlantaElectrica : Equipo
{
    protected PlantaElectrica()
    {
    }

    public PlantaElectrica(
        int hotelId,
        string numeroSerie,
        string marca,
        string ubicacionHotel,
        DateTime fechaInstalacion,
        decimal potenciaKva)
        : base(hotelId, numeroSerie, marca, ubicacionHotel, fechaInstalacion)
    {
        if (potenciaKva <= 0)
            throw new ReglaNegocioException("La potencia en kVA debe ser mayor que cero.");

        PotenciaKva = potenciaKva;
    }

    public decimal PotenciaKva { get; private set; }

    public override string TipoEquipoNombre => "Planta Eléctrica";
    public override int DiasVentanaAlertaPreventiva => 10;

    public override DateTime CalcularProximoMantenimiento(DateTime fechaReferencia)
        => fechaReferencia.Date.AddMonths(4);

    public override string ObtenerEspecificacionTecnica()
        => $"{base.ObtenerEspecificacionTecnica()} · {PotenciaKva:N0} kVA";
}
