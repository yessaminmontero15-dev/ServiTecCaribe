using ServiTec.Domain.Exceptions;

namespace ServiTec.Domain.Entities;

/// <summary>
/// Clase base abstracta para todos los equipos técnicos atendidos por ServiTec Caribe.
/// </summary>
public abstract class Equipo
{
    protected Equipo()
    {
        NumeroSerie = string.Empty;
        Marca = string.Empty;
        UbicacionHotel = string.Empty;
    }

    protected Equipo(
        int hotelId,
        string numeroSerie,
        string marca,
        string ubicacionHotel,
        DateTime fechaInstalacion)
    {
        if (hotelId <= 0)
            throw new ReglaNegocioException("El equipo debe estar asociado a un hotel válido.");
        if (string.IsNullOrWhiteSpace(numeroSerie))
            throw new ReglaNegocioException("El número de serie es obligatorio.");
        if (string.IsNullOrWhiteSpace(marca))
            throw new ReglaNegocioException("La marca del equipo es obligatoria.");
        if (string.IsNullOrWhiteSpace(ubicacionHotel))
            throw new ReglaNegocioException("La ubicación en el hotel es obligatoria.");
        if (fechaInstalacion.Date > DateTime.Today)
            throw new ReglaNegocioException("La fecha de instalación no puede ser futura.");

        HotelId = hotelId;
        NumeroSerie = numeroSerie.Trim().ToUpperInvariant();
        Marca = marca.Trim();
        UbicacionHotel = ubicacionHotel.Trim();
        FechaInstalacion = fechaInstalacion.Date;
    }

    public int Id { get; private set; }
    public string NumeroSerie { get; private set; }
    public string Marca { get; private set; }
    public string UbicacionHotel { get; private set; }
    public DateTime FechaInstalacion { get; private set; }
    public DateTime? FechaUltimoMantenimiento { get; private set; }

    public int HotelId { get; private set; }
    public Hotel? Hotel { get; private set; }

    /// <summary>
    /// Nombre legible del tipo de equipo para presentación y reportes.
    /// </summary>
    public abstract string TipoEquipoNombre { get; }

    /// <summary>
    /// Cada tipo de equipo define su propia fórmula para calcular la próxima fecha preventiva.
    /// </summary>
    public abstract DateTime CalcularProximoMantenimiento(DateTime fechaReferencia);

    public DateTime ObtenerProximoMantenimientoProgramado()
    {
        var fechaBase = FechaUltimoMantenimiento ?? FechaInstalacion;
        return CalcularProximoMantenimiento(fechaBase);
    }

    /// <summary>
    /// Margen común de días previos para alertas preventivas; las subclases pueden ajustarlo.
    /// </summary>
    public virtual int DiasVentanaAlertaPreventiva => 7;

    /// <summary>
    /// Resumen técnico base que las subclases enriquecen con sus datos específicos.
    /// </summary>
    public virtual string ObtenerEspecificacionTecnica() => $"{Marca} · Serie {NumeroSerie}";

    public void RegistrarMantenimientoRealizado(DateTime fechaMantenimiento)
    {
        if (fechaMantenimiento.Date < FechaInstalacion.Date)
            throw new ReglaNegocioException("La fecha de mantenimiento no puede ser anterior a la instalación.");

        FechaUltimoMantenimiento = fechaMantenimiento.Date;
    }
}
