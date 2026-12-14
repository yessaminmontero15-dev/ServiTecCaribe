using ServiTec.Domain.Enums;

namespace ServiTec.Domain.Interfaces;

/// <summary>
/// Contrato de capacidad para equipos físicos que pueden retirarse del hotel y trasladarse al taller.
/// </summary>
public interface ITrasladableAlTaller
{
    UbicacionOperativaEquipo UbicacionOperativa { get; }
    string? MotivoTrasladoActual { get; }
    void TrasladarAlTaller(string motivo);
    void RetornarAlHotel();
}
