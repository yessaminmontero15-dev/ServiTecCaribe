using ServiTec.Domain.Exceptions;
using ServiTec.Domain.Interfaces;

namespace ServiTec.Domain.Entities;

public class CamaraFrigorifica : Equipo, IRegistraTemperatura
{
    protected CamaraFrigorifica()
    {
    }

    public CamaraFrigorifica(
        int hotelId,
        string numeroSerie,
        string marca,
        string ubicacionHotel,
        DateTime fechaInstalacion,
        decimal temperaturaObjetivoCelsius)
        : base(hotelId, numeroSerie, marca, ubicacionHotel, fechaInstalacion)
    {
        if (temperaturaObjetivoCelsius is < -40m or > 20m)
            throw new ReglaNegocioException("La temperatura objetivo debe estar entre -40 °C y 20 °C.");

        TemperaturaObjetivoCelsius = temperaturaObjetivoCelsius;
    }

    public decimal TemperaturaObjetivoCelsius { get; private set; }
    public decimal? UltimaTemperaturaRegistrada { get; private set; }
    public DateTime? FechaUltimaLecturaTemperatura { get; private set; }

    public override string TipoEquipoNombre => "Cámara Frigorífica";

    public override DateTime CalcularProximoMantenimiento(DateTime fechaReferencia)
        => fechaReferencia.Date.AddMonths(2);

    public override string ObtenerEspecificacionTecnica()
    {
        var lectura = UltimaTemperaturaRegistrada.HasValue
            ? $" · Última: {UltimaTemperaturaRegistrada:N1} °C"
            : string.Empty;
        return $"{base.ObtenerEspecificacionTecnica()} · Obj. {TemperaturaObjetivoCelsius:N1} °C{lectura}";
    }

    public void RegistrarTemperaturaVisita(decimal temperaturaCelsius, DateTime fechaVisita)
    {
        if (temperaturaCelsius is < -60m or > 50m)
            throw new ReglaNegocioException("La temperatura medida está fuera del rango operativo permitido (-60 °C a 50 °C).");

        UltimaTemperaturaRegistrada = temperaturaCelsius;
        FechaUltimaLecturaTemperatura = fechaVisita;
    }
}
