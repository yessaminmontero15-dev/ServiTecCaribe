using ServiTec.Application.DTOs;
using ServiTec.Domain.Entities;
using ServiTec.Domain.Enums;
using ServiTec.Domain.Repositories;

namespace ServiTec.Application.Interfaces;

public interface IOrdenCerradaObserver
{
    int OrdenEjecucion { get; }
    Task OnOrdenCerradaAsync(OrdenTrabajo orden, IUnitOfWork uow, CancellationToken ct = default);
}

public interface INotificadorHotel
{
    Task<NotificacionHotel> EnviarAvisoCierreAsync(Hotel hotel, OrdenTrabajo orden, CancellationToken ct = default);
}

public interface IEquipoService
{
    Task<IReadOnlyList<HotelDto>> ListarHotelesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<EquipoResumenDto>> ListarEquiposPorHotelAsync(int? hotelId, CancellationToken ct = default);
    Task<EquipoResumenDto> RegistrarEquipoAsync(CrearEquipoCommand command, CancellationToken ct = default);
    Task TrasladarAlTallerAsync(int equipoId, string motivo, CancellationToken ct = default);
    Task RetornarAlHotelAsync(int equipoId, CancellationToken ct = default);
}

public interface IOrdenTrabajoService
{
    Task<IReadOnlyList<OrdenTrabajoResumenDto>> ListarOrdenesAsync(EstadoOrden? estado = null, int? hotelId = null, CancellationToken ct = default);
    Task<IReadOnlyList<TecnicoDto>> ListarTecnicosActivosAsync(CancellationToken ct = default);
    Task<IReadOnlyList<RepuestoDto>> ListarRepuestosAsync(CancellationToken ct = default);
    Task<IReadOnlyList<NotificacionHotelDto>> ListarNotificacionesRecientesAsync(CancellationToken ct = default);

    Task<OrdenTrabajoResumenDto> CrearOrdenAsync(CrearOrdenTrabajoCommand command, CancellationToken ct = default);
    Task AsignarTecnicoAsync(int ordenId, int tecnicoId, CancellationToken ct = default);
    Task IniciarOrdenAsync(int ordenId, CancellationToken ct = default);
    Task CerrarOrdenAsync(CerrarOrdenCommand command, CancellationToken ct = default);
}

public interface IReportesQueryRepository
{
    Task<IReadOnlyList<HorasPorTecnicoDto>> ObtenerHorasPorTecnicoAsync(DateTime? desde, DateTime? hasta, CancellationToken ct = default);
    Task<IReadOnlyList<EquipoConMasFallasDto>> ObtenerEquiposConMasFallasAsync(int top = 20, CancellationToken ct = default);
    Task<IReadOnlyList<CostoRepuestosPorHotelDto>> ObtenerCostoRepuestosPorHotelEfCoreAsync(DateTime? desde, DateTime? hasta, CancellationToken ct = default);
    Task<IReadOnlyList<OrdenVencidaDto>> ObtenerOrdenesVencidasAsync(DateTime fechaReferencia, CancellationToken ct = default);
}

public interface ICostoRepuestosAdoQuery
{
    Task<IReadOnlyList<CostoRepuestosPorHotelDto>> ObtenerCostoRepuestosPorHotelAdoAsync(DateTime? desde, DateTime? hasta, CancellationToken ct = default);
}

public interface IReporteService
{
    Task<IReadOnlyList<HorasPorTecnicoDto>> ObtenerHorasPorTecnicoAsync(DateTime? desde = null, DateTime? hasta = null, CancellationToken ct = default);
    Task<IReadOnlyList<EquipoConMasFallasDto>> ObtenerEquiposConMasFallasAsync(int top = 20, CancellationToken ct = default);
    Task<IReadOnlyList<CostoRepuestosPorHotelDto>> ObtenerCostoRepuestosPorHotelEfCoreAsync(DateTime? desde = null, DateTime? hasta = null, CancellationToken ct = default);
    Task<IReadOnlyList<CostoRepuestosPorHotelDto>> ObtenerCostoRepuestosPorHotelAdoAsync(DateTime? desde = null, DateTime? hasta = null, CancellationToken ct = default);
    Task<IReadOnlyList<OrdenVencidaDto>> ObtenerOrdenesVencidasAsync(DateTime? fechaReferencia = null, CancellationToken ct = default);
}

public interface IConsultasLecturaRepository
{
    Task<IReadOnlyList<HotelDto>> ListarHotelesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<EquipoResumenDto>> ListarEquiposPorHotelAsync(int? hotelId, CancellationToken ct = default);
    Task<IReadOnlyList<OrdenTrabajoResumenDto>> ListarOrdenesAsync(EstadoOrden? estado, int? hotelId, CancellationToken ct = default);
    Task<IReadOnlyList<TecnicoDto>> ListarTecnicosActivosAsync(CancellationToken ct = default);
    Task<IReadOnlyList<RepuestoDto>> ListarRepuestosAsync(CancellationToken ct = default);
    Task<IReadOnlyList<NotificacionHotelDto>> ListarNotificacionesRecientesAsync(int maximo = 20, CancellationToken ct = default);
}
