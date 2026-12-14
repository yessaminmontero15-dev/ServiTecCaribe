using ServiTec.Domain.Enums;

namespace ServiTec.Application.DTOs;

public enum TipoEquipoRegistro
{
    AireAcondicionado = 1,
    Caldera = 2,
    Ascensor = 3,
    CamaraFrigorifica = 4,
    PlantaElectrica = 5
}

public sealed record CrearEquipoCommand(
    int HotelId,
    TipoEquipoRegistro TipoEquipo,
    string NumeroSerie,
    string Marca,
    string UbicacionHotel,
    DateTime FechaInstalacion,
    decimal ValorParametroEspecifico);

public sealed record CrearOrdenTrabajoCommand(
    int EquipoId,
    TipoMantenimiento TipoMantenimiento,
    string Descripcion,
    DateTime FechaLimite);

public sealed record ItemRepuestoUsadoCommand(int RepuestoId, int Cantidad);

public sealed record CerrarOrdenCommand(
    int OrdenId,
    decimal HorasTrabajadas,
    IReadOnlyList<ItemRepuestoUsadoCommand> RepuestosUsados,
    decimal? TemperaturaRegistrada,
    string? NotasCierre);
