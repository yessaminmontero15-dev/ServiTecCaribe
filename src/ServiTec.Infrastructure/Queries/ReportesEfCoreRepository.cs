using Microsoft.EntityFrameworkCore;
using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.Domain.Enums;
using ServiTec.Infrastructure.Persistence;

namespace ServiTec.Infrastructure.Queries;

public sealed class ReportesEfCoreRepository : IReportesQueryRepository
{
    private readonly IDbContextFactory<ServiTecDbContext> _contextFactory;

    public ReportesEfCoreRepository(IDbContextFactory<ServiTecDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<IReadOnlyList<HorasPorTecnicoDto>> ObtenerHorasPorTecnicoAsync(
        DateTime? desde,
        DateTime? hasta,
        CancellationToken ct = default)
    {
        await using var db = await _contextFactory.CreateDbContextAsync(ct);

        var query = db.OrdenesTrabajo
            .AsNoTracking()
            .Where(o => o.Estado == EstadoOrden.Cerrada && o.TecnicoId != null);

        if (desde.HasValue)
            query = query.Where(o => o.FechaCierre >= desde.Value);
        if (hasta.HasValue)
            query = query.Where(o => o.FechaCierre <= hasta.Value);

        var resultados = await query
            .GroupBy(o => new
            {
                TecnicoId = o.TecnicoId!.Value,
                o.Tecnico!.NombreCompleto,
                o.Tecnico.Especialidad
            })
            .Select(g => new
            {
                g.Key.TecnicoId,
                g.Key.NombreCompleto,
                g.Key.Especialidad,
                OrdenesCerradas = g.Count(),
                TotalHoras = g.Sum(x => (double)x.HorasTrabajadas)
            })
            .OrderByDescending(x => x.TotalHoras)
            .ToListAsync(ct);

        return resultados
            .Select(x => new HorasPorTecnicoDto(
                x.TecnicoId,
                x.NombreCompleto,
                x.Especialidad,
                x.OrdenesCerradas,
                Convert.ToDecimal(x.TotalHoras)))
            .ToList();
    }

    public async Task<IReadOnlyList<EquipoConMasFallasDto>> ObtenerEquiposConMasFallasAsync(
        int top = 20,
        CancellationToken ct = default)
    {
        await using var db = await _contextFactory.CreateDbContextAsync(ct);

        var resultados = await db.OrdenesTrabajo
            .AsNoTracking()
            .Where(o => o.TipoMantenimiento == TipoMantenimiento.Correctivo)
            .GroupBy(o => new
            {
                o.EquipoId,
                o.Equipo!.NumeroSerie,
                TipoEquipo = EF.Property<string>(o.Equipo, "TipoEquipo"),
                HotelNombre = o.Equipo.Hotel!.Nombre
            })
            .Select(g => new
            {
                g.Key.EquipoId,
                g.Key.NumeroSerie,
                g.Key.TipoEquipo,
                g.Key.HotelNombre,
                TotalFallas = g.Count()
            })
            .OrderByDescending(x => x.TotalFallas)
            .ThenBy(x => x.NumeroSerie)
            .Take(top)
            .ToListAsync(ct);

        return resultados
            .Select(x => new EquipoConMasFallasDto(
                x.EquipoId,
                x.NumeroSerie,
                EfConsultasLecturaRepository.FormatearTipoEquipo(x.TipoEquipo),
                x.HotelNombre,
                x.TotalFallas))
            .ToList();
    }

    public async Task<IReadOnlyList<CostoRepuestosPorHotelDto>> ObtenerCostoRepuestosPorHotelEfCoreAsync(
        DateTime? desde,
        DateTime? hasta,
        CancellationToken ct = default)
    {
        await using var db = await _contextFactory.CreateDbContextAsync(ct);

        var query = db.OrdenesRepuestos
            .AsNoTracking()
            .Where(r => r.OrdenTrabajo != null && r.OrdenTrabajo.Estado == EstadoOrden.Cerrada);

        if (desde.HasValue)
            query = query.Where(r => r.OrdenTrabajo!.FechaCierre >= desde.Value);
        if (hasta.HasValue)
            query = query.Where(r => r.OrdenTrabajo!.FechaCierre <= hasta.Value);

        var resultados = await query
            .GroupBy(r => new
            {
                r.OrdenTrabajo!.Equipo!.HotelId,
                HotelNombre = r.OrdenTrabajo.Equipo.Hotel!.Nombre,
                Contrato = r.OrdenTrabajo.Equipo.Hotel.Contrato
            })
            .Select(g => new
            {
                g.Key.HotelId,
                g.Key.HotelNombre,
                g.Key.Contrato,
                CantidadOrdenesConRepuestos = g.Select(x => x.OrdenTrabajoId).Distinct().Count(),
                TotalUnidadesUsadas = g.Sum(x => x.Cantidad),
                CostoTotalRepuestos = g.Sum(x => (double)x.Cantidad * (double)x.PrecioUnitarioAplicado)
            })
            .OrderByDescending(x => x.CostoTotalRepuestos)
            .ToListAsync(ct);

        return resultados
            .Select(x => new CostoRepuestosPorHotelDto(
                x.HotelId,
                x.HotelNombre,
                x.Contrato,
                x.CantidadOrdenesConRepuestos,
                x.TotalUnidadesUsadas,
                Convert.ToDecimal(x.CostoTotalRepuestos)))
            .ToList();
    }

    public async Task<IReadOnlyList<OrdenVencidaDto>> ObtenerOrdenesVencidasAsync(
        DateTime fechaReferencia,
        CancellationToken ct = default)
    {
        await using var db = await _contextFactory.CreateDbContextAsync(ct);

        var filas = await db.OrdenesTrabajo
            .AsNoTracking()
            .Where(o => o.Estado != EstadoOrden.Cerrada && o.FechaLimite < fechaReferencia)
            .OrderBy(o => o.FechaLimite)
            .Select(o => new
            {
                o.Id,
                o.CodigoOrden,
                HotelNombre = o.Equipo!.Hotel!.Nombre,
                TipoEquipo = EF.Property<string>(o.Equipo, "TipoEquipo"),
                o.Equipo.NumeroSerie,
                TecnicoNombre = o.Tecnico != null ? o.Tecnico.NombreCompleto : null,
                o.Prioridad,
                o.Estado,
                o.FechaLimite
            })
            .ToListAsync(ct);

        return filas
            .Select(x => new OrdenVencidaDto(
                x.Id,
                x.CodigoOrden,
                x.HotelNombre,
                EfConsultasLecturaRepository.FormatearTipoEquipo(x.TipoEquipo),
                x.NumeroSerie,
                x.TecnicoNombre,
                x.Prioridad,
                x.Estado,
                x.FechaLimite,
                Math.Max(1, (int)(fechaReferencia.Date - x.FechaLimite.Date).TotalDays)))
            .ToList();
    }
}
