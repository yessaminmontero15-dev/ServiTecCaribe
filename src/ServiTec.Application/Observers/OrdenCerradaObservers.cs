using ServiTec.Application.Interfaces;
using ServiTec.Domain.Entities;
using ServiTec.Domain.Exceptions;
using ServiTec.Domain.Repositories;

namespace ServiTec.Application.Observers;

/// <summary>
/// Descuenta del inventario las unidades de repuestos consumidas al cerrar una orden.
/// </summary>
public sealed class ActualizadorInventarioObserver : IOrdenCerradaObserver
{
    public int OrdenEjecucion => 10;

    public Task OnOrdenCerradaAsync(OrdenTrabajo orden, IUnitOfWork uow, CancellationToken ct = default)
    {
        foreach (var item in orden.RepuestosUsados)
        {
            if (item.Repuesto is null)
                throw new ReglaNegocioException($"No se pudo resolver el repuesto {item.RepuestoId} al actualizar inventario.");

            item.Repuesto.DescontarStock(item.Cantidad);
        }

        return Task.CompletedTask;
    }
}

/// <summary>
/// Envía y registra la notificación al hotel correspondiente cuando una orden pasa a estado Cerrada.
/// </summary>
public sealed class NotificadorHotelObserver : IOrdenCerradaObserver
{
    private readonly INotificadorHotel _notificador;

    public NotificadorHotelObserver(INotificadorHotel notificador)
    {
        _notificador = notificador;
    }

    public int OrdenEjecucion => 20;

    public async Task OnOrdenCerradaAsync(OrdenTrabajo orden, IUnitOfWork uow, CancellationToken ct = default)
    {
        var hotel = orden.Equipo?.Hotel
            ?? throw new ReglaNegocioException("No se encontró el hotel del equipo para enviar el aviso de cierre.");

        var notificacion = await _notificador.EnviarAvisoCierreAsync(hotel, orden, ct);
        await uow.Notificaciones.AgregarAsync(notificacion, ct);
    }
}
