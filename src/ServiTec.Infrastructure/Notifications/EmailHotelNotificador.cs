using ServiTec.Application.Interfaces;
using ServiTec.Domain.Entities;

namespace ServiTec.Infrastructure.Notifications;

public sealed class EmailHotelNotificador : INotificadorHotel
{
    public Task<NotificacionHotel> EnviarAvisoCierreAsync(
        Hotel hotel,
        OrdenTrabajo orden,
        CancellationToken ct = default)
    {
        var equipoDesc = orden.Equipo?.TipoEquipoNombre ?? "Equipo";
        var serie = orden.Equipo?.NumeroSerie ?? "N/A";
        var asunto = $"[ServiTec Caribe] Orden {orden.CodigoOrden} cerrada - {hotel.Nombre}";
        var mensaje =
            $"Estimado equipo de {hotel.Nombre}: la orden {orden.CodigoOrden} ({orden.TipoMantenimiento}) " +
            $"para {equipoDesc} (Serie: {serie}) fue cerrada el {orden.FechaCierre:dd/MM/yyyy HH:mm} " +
            $"con {orden.HorasTrabajadas:N1} h trabajadas.";

        var registro = new NotificacionHotel(
            hotel.Id,
            orden.Id,
            hotel.EmailContacto,
            asunto,
            mensaje,
            DateTime.Now);

        return Task.FromResult(registro);
    }
}
