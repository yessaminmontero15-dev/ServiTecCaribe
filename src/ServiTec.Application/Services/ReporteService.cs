using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;

namespace ServiTec.Application.Services;

public sealed class ReporteService : IReporteService
{
    private readonly IReportesQueryRepository _reportesEfCore;
    private readonly ICostoRepuestosAdoQuery _reporteAdo;

    public ReporteService(
        IReportesQueryRepository reportesEfCore,
        ICostoRepuestosAdoQuery reporteAdo)
    {
        _reportesEfCore = reportesEfCore;
        _reporteAdo = reporteAdo;
    }

    public Task<IReadOnlyList<HorasPorTecnicoDto>> ObtenerHorasPorTecnicoAsync(
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken ct = default)
        => _reportesEfCore.ObtenerHorasPorTecnicoAsync(desde, hasta, ct);

    public Task<IReadOnlyList<EquipoConMasFallasDto>> ObtenerEquiposConMasFallasAsync(
        int top = 20,
        CancellationToken ct = default)
        => _reportesEfCore.ObtenerEquiposConMasFallasAsync(top, ct);

    public Task<IReadOnlyList<CostoRepuestosPorHotelDto>> ObtenerCostoRepuestosPorHotelEfCoreAsync(
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken ct = default)
        => _reportesEfCore.ObtenerCostoRepuestosPorHotelEfCoreAsync(desde, hasta, ct);

    public Task<IReadOnlyList<CostoRepuestosPorHotelDto>> ObtenerCostoRepuestosPorHotelAdoAsync(
        DateTime? desde = null,
        DateTime? hasta = null,
        CancellationToken ct = default)
        => _reporteAdo.ObtenerCostoRepuestosPorHotelAdoAsync(desde, hasta, ct);

    public Task<IReadOnlyList<OrdenVencidaDto>> ObtenerOrdenesVencidasAsync(
        DateTime? fechaReferencia = null,
        CancellationToken ct = default)
        => _reportesEfCore.ObtenerOrdenesVencidasAsync(fechaReferencia ?? DateTime.Now, ct);
}
