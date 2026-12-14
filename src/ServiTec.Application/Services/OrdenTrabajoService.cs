using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.Domain.Entities;
using ServiTec.Domain.Enums;
using ServiTec.Domain.Exceptions;
using ServiTec.Domain.Interfaces;
using ServiTec.Domain.Repositories;

namespace ServiTec.Application.Services;

public sealed class OrdenTrabajoService : IOrdenTrabajoService
{
    private readonly IUnitOfWorkFactory _uowFactory;
    private readonly IConsultasLecturaRepository _consultas;
    private readonly ICalculadoraPrioridad _calculadoraPrioridad;
    private readonly IReadOnlyList<IOrdenCerradaObserver> _observadoresCierre;

    public OrdenTrabajoService(
        IUnitOfWorkFactory uowFactory,
        IConsultasLecturaRepository consultas,
        ICalculadoraPrioridad calculadoraPrioridad,
        IEnumerable<IOrdenCerradaObserver> observadoresCierre)
    {
        _uowFactory = uowFactory;
        _consultas = consultas;
        _calculadoraPrioridad = calculadoraPrioridad;
        _observadoresCierre = observadoresCierre.OrderBy(o => o.OrdenEjecucion).ToList();
    }

    public Task<IReadOnlyList<OrdenTrabajoResumenDto>> ListarOrdenesAsync(
        EstadoOrden? estado = null,
        int? hotelId = null,
        CancellationToken ct = default)
        => _consultas.ListarOrdenesAsync(estado, hotelId, ct);

    public Task<IReadOnlyList<TecnicoDto>> ListarTecnicosActivosAsync(CancellationToken ct = default)
        => _consultas.ListarTecnicosActivosAsync(ct);

    public Task<IReadOnlyList<RepuestoDto>> ListarRepuestosAsync(CancellationToken ct = default)
        => _consultas.ListarRepuestosAsync(ct);

    public Task<IReadOnlyList<NotificacionHotelDto>> ListarNotificacionesRecientesAsync(CancellationToken ct = default)
        => _consultas.ListarNotificacionesRecientesAsync(20, ct);

    public async Task<OrdenTrabajoResumenDto> CrearOrdenAsync(CrearOrdenTrabajoCommand command, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        await using var uow = await _uowFactory.CreateAsync(ct);

        var equipo = await uow.Equipos.ObtenerPorIdConHotelAsync(command.EquipoId, ct)
            ?? throw new ReglaNegocioException($"No existe el equipo con Id {command.EquipoId}.");

        var hotel = equipo.Hotel
            ?? throw new ReglaNegocioException("El equipo no tiene un hotel asociado.");

        var ahora = DateTime.Now;
        var prioridad = _calculadoraPrioridad.Calcular(equipo, hotel, command.TipoMantenimiento);
        var codigo = $"OT-{ahora:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..5].ToUpperInvariant()}";

        var orden = new OrdenTrabajo(
            codigo,
            equipo,
            command.TipoMantenimiento,
            prioridad,
            command.Descripcion,
            ahora,
            command.FechaLimite);

        await uow.Ordenes.AgregarAsync(orden, ct);
        await uow.SaveChangesAsync(ct);

        return new OrdenTrabajoResumenDto(
            orden.Id,
            orden.CodigoOrden,
            equipo.Id,
            equipo.TipoEquipoNombre,
            equipo.NumeroSerie,
            hotel.Id,
            hotel.Nombre,
            hotel.Contrato,
            null,
            null,
            orden.TipoMantenimiento,
            orden.Estado,
            orden.Prioridad,
            orden.Descripcion,
            orden.FechaCreacion,
            orden.FechaLimite,
            orden.FechaCierre,
            orden.HorasTrabajadas,
            orden.TemperaturaRegistradaAlCerrar,
            orden.EstaVencida(ahora),
            equipo is IRegistraTemperatura);
    }

    public async Task AsignarTecnicoAsync(int ordenId, int tecnicoId, CancellationToken ct = default)
    {
        await using var uow = await _uowFactory.CreateAsync(ct);

        var orden = await uow.Ordenes.ObtenerPorIdConDetallesAsync(ordenId, ct)
            ?? throw new ReglaNegocioException($"No existe la orden con Id {ordenId}.");

        var tecnico = await uow.Tecnicos.ObtenerPorIdConCertificacionesAsync(tecnicoId, ct)
            ?? throw new ReglaNegocioException($"No existe el técnico con Id {tecnicoId}.");

        orden.AsignarTecnico(tecnico, DateTime.Now);
        await uow.SaveChangesAsync(ct);
    }

    public async Task IniciarOrdenAsync(int ordenId, CancellationToken ct = default)
    {
        await using var uow = await _uowFactory.CreateAsync(ct);

        var orden = await uow.Ordenes.ObtenerPorIdConDetallesAsync(ordenId, ct)
            ?? throw new ReglaNegocioException($"No existe la orden con Id {ordenId}.");

        orden.IniciarTrabajo(DateTime.Now);
        await uow.SaveChangesAsync(ct);
    }

    public async Task CerrarOrdenAsync(CerrarOrdenCommand command, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        await using var uow = await _uowFactory.CreateAsync(ct);

        var orden = await uow.Ordenes.ObtenerPorIdConDetallesAsync(command.OrdenId, ct)
            ?? throw new ReglaNegocioException($"No existe la orden con Id {command.OrdenId}.");

        var itemsAgrupados = command.RepuestosUsados
            .Where(r => r.Cantidad > 0)
            .GroupBy(r => r.RepuestoId)
            .Select(g => new { RepuestoId = g.Key, Cantidad = g.Sum(x => x.Cantidad) })
            .ToList();

        var repuestosEntities = itemsAgrupados.Count == 0
            ? Array.Empty<Repuesto>()
            : await uow.Repuestos.ObtenerPorIdsAsync(itemsAgrupados.Select(i => i.RepuestoId), ct);

        var mapaRepuestos = repuestosEntities.ToDictionary(r => r.Id);
        var tuplasRepuestos = new List<(Repuesto Repuesto, int Cantidad)>();

        foreach (var item in itemsAgrupados)
        {
            if (!mapaRepuestos.TryGetValue(item.RepuestoId, out var repuesto))
                throw new ReglaNegocioException($"No existe el repuesto con Id {item.RepuestoId}.");

            tuplasRepuestos.Add((repuesto, item.Cantidad));
        }

        orden.Cerrar(
            command.HorasTrabajadas,
            tuplasRepuestos,
            command.TemperaturaRegistrada,
            command.NotasCierre,
            DateTime.Now);

        foreach (var observador in _observadoresCierre)
        {
            await observador.OnOrdenCerradaAsync(orden, uow, ct);
        }

        await uow.SaveChangesAsync(ct);
    }
}
