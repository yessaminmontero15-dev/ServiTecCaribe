using Microsoft.EntityFrameworkCore;
using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.Application.Services;
using ServiTec.Domain.Enums;
using ServiTec.Domain.Interfaces;
using ServiTec.Infrastructure.Persistence;

namespace ServiTec.Infrastructure.Queries;

public sealed class EfConsultasLecturaRepository : IConsultasLecturaRepository
{
    private readonly IDbContextFactory<ServiTecDbContext> _contextFactory;

    public EfConsultasLecturaRepository(IDbContextFactory<ServiTecDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<IReadOnlyList<HotelDto>> ListarHotelesAsync(CancellationToken ct = default)
    {
        await using var db = await _contextFactory.CreateDbContextAsync(ct);

        return await db.Hoteles
            .AsNoTracking()
            .OrderBy(h => h.Nombre)
            .Select(h => new HotelDto(h.Id, h.Nombre, h.Direccion, h.EmailContacto, h.Contrato))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<EquipoResumenDto>> ListarEquiposPorHotelAsync(int? hotelId, CancellationToken ct = default)
    {
        await using var db = await _contextFactory.CreateDbContextAsync(ct);

        var query = db.Equipos
            .AsNoTracking()
            .Include(e => e.Hotel)
            .AsQueryable();

        if (hotelId.HasValue)
            query = query.Where(e => e.HotelId == hotelId.Value);

        var equipos = await query
            .OrderBy(e => e.Hotel!.Nombre)
            .ThenBy(e => e.NumeroSerie)
            .ToListAsync(ct);

        return equipos
            .Select(e => EquipoService.MapearResumen(e, e.Hotel?.Nombre ?? string.Empty))
            .ToList();
    }

    public async Task<IReadOnlyList<OrdenTrabajoResumenDto>> ListarOrdenesAsync(
        EstadoOrden? estado,
        int? hotelId,
        CancellationToken ct = default)
    {
        await using var db = await _contextFactory.CreateDbContextAsync(ct);
        var ahora = DateTime.Now;

        var query = db.OrdenesTrabajo
            .AsNoTracking()
            .AsQueryable();

        if (estado.HasValue)
            query = query.Where(o => o.Estado == estado.Value);

        if (hotelId.HasValue)
            query = query.Where(o => o.Equipo!.HotelId == hotelId.Value);

        var filas = await query
            .OrderByDescending(o => o.Prioridad)
            .ThenBy(o => o.FechaLimite)
            .Select(o => new
            {
                o.Id,
                o.CodigoOrden,
                o.EquipoId,
                TipoEquipo = EF.Property<string>(o.Equipo!, "TipoEquipo"),
                o.Equipo!.NumeroSerie,
                o.Equipo.HotelId,
                HotelNombre = o.Equipo.Hotel!.Nombre,
                ContratoHotel = o.Equipo.Hotel.Contrato,
                o.TecnicoId,
                TecnicoNombre = o.Tecnico != null ? o.Tecnico.NombreCompleto : null,
                o.TipoMantenimiento,
                o.Estado,
                o.Prioridad,
                o.Descripcion,
                o.FechaCreacion,
                o.FechaLimite,
                o.FechaCierre,
                o.HorasTrabajadas,
                o.TemperaturaRegistradaAlCerrar
            })
            .ToListAsync(ct);

        return filas
            .Select(x => new OrdenTrabajoResumenDto(
                x.Id,
                x.CodigoOrden,
                x.EquipoId,
                FormatearTipoEquipo(x.TipoEquipo),
                x.NumeroSerie,
                x.HotelId,
                x.HotelNombre,
                x.ContratoHotel,
                x.TecnicoId,
                x.TecnicoNombre,
                x.TipoMantenimiento,
                x.Estado,
                x.Prioridad,
                x.Descripcion,
                x.FechaCreacion,
                x.FechaLimite,
                x.FechaCierre,
                x.HorasTrabajadas,
                x.TemperaturaRegistradaAlCerrar,
                x.Estado != EstadoOrden.Cerrada && x.FechaLimite < ahora,
                x.TipoEquipo == "CamaraFrigorifica"))
            .ToList();
    }

    public async Task<IReadOnlyList<TecnicoDto>> ListarTecnicosActivosAsync(CancellationToken ct = default)
    {
        await using var db = await _contextFactory.CreateDbContextAsync(ct);
        var hoy = DateTime.Today;

        var tecnicos = await db.Tecnicos
            .AsNoTracking()
            .Include(t => t.Certificaciones)
            .Where(t => t.Activo)
            .OrderBy(t => t.NombreCompleto)
            .ToListAsync(ct);

        return tecnicos
            .Select(t => new TecnicoDto(
                t.Id,
                t.NombreCompleto,
                t.Especialidad,
                t.Telefono,
                t.Activo,
                t.Certificaciones
                    .Where(c => c.EstaVigenteEn(hoy))
                    .Select(c => c.CodigoCertificacion)
                    .ToList()))
            .ToList();
    }

    public async Task<IReadOnlyList<RepuestoDto>> ListarRepuestosAsync(CancellationToken ct = default)
    {
        await using var db = await _contextFactory.CreateDbContextAsync(ct);

        return await db.Repuestos
            .AsNoTracking()
            .OrderBy(r => r.Nombre)
            .Select(r => new RepuestoDto(r.Id, r.Codigo, r.Nombre, r.PrecioUnitario, r.StockActual, r.StockMinimo))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<NotificacionHotelDto>> ListarNotificacionesRecientesAsync(int maximo = 20, CancellationToken ct = default)
    {
        await using var db = await _contextFactory.CreateDbContextAsync(ct);

        return await (
            from n in db.NotificacionesHoteles.AsNoTracking()
            join h in db.Hoteles.AsNoTracking() on n.HotelId equals h.Id
            join o in db.OrdenesTrabajo.AsNoTracking() on n.OrdenTrabajoId equals o.Id
            orderby n.FechaEnvio descending
            select new NotificacionHotelDto(
                n.Id,
                h.Nombre,
                o.CodigoOrden,
                n.DestinatarioEmail,
                n.Asunto,
                n.Mensaje,
                n.FechaEnvio))
            .Take(maximo)
            .ToListAsync(ct);
    }

    internal static string FormatearTipoEquipo(string discriminador) => discriminador switch
    {
        "AireAcondicionado" => "Aire Acondicionado",
        "CamaraFrigorifica" => "Cámara Frigorífica",
        "PlantaElectrica" => "Planta Eléctrica",
        _ => discriminador
    };
}
