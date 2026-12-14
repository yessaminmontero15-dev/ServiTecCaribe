namespace ServiTec.Domain.Interfaces;

/// <summary>
/// Contrato para equipos que exigen registro de temperatura en cada visita de mantenimiento.
/// </summary>
public interface IRegistraTemperatura
{
    decimal TemperaturaObjetivoCelsius { get; }
    decimal? UltimaTemperaturaRegistrada { get; }
    DateTime? FechaUltimaLecturaTemperatura { get; }
    void RegistrarTemperaturaVisita(decimal temperaturaCelsius, DateTime fechaVisita);
}
