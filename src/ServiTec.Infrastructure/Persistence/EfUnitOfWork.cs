using Microsoft.EntityFrameworkCore;
using ServiTec.Domain.Entities;
using ServiTec.Domain.Repositories;

namespace ServiTec.Infrastructure.Persistence;

public sealed class EfUnitOfWorkFactory : IUnitOfWorkFactory
{
    private readonly IDbContextFactory<ServiTecDbContext> _contextFactory;

    public EfUnitOfWorkFactory(IDbContextFactory<ServiTecDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<IUnitOfWork> CreateAsync(CancellationToken ct = default)
    {
        var context = await _contextFactory.CreateDbContextAsync(ct);
        return new EfUnitOfWork(context);
    }
}

public sealed class EfUnitOfWork : IUnitOfWork
{
    private readonly ServiTecDbContext _context;

    public EfUnitOfWork(ServiTecDbContext context)
    {
        _context = context;
        Hoteles = new EfHotelRepository(_context);
        Equipos = new EfEquipoRepository(_context);
        Tecnicos = new EfTecnicoRepository(_context);
        Repuestos = new EfRepuestoRepository(_context);
        Ordenes = new EfOrdenTrabajoRepository(_context);
        Notificaciones = new EfNotificacionHotelRepository(_context);
    }

    public IHotelRepository Hoteles { get; }
    public IEquipoRepository Equipos { get; }
    public ITecnicoRepository Tecnicos { get; }
    public IRepuestoRepository Repuestos { get; }
    public IOrdenTrabajoRepository Ordenes { get; }
    public INotificacionHotelRepository Notificaciones { get; }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _context.SaveChangesAsync(ct);

    public ValueTask DisposeAsync()
        => _context.DisposeAsync();
}

internal sealed class EfHotelRepository : IHotelRepository
{
    private readonly ServiTecDbContext _db;

    public EfHotelRepository(ServiTecDbContext db) => _db = db;

    public async Task<IReadOnlyList<Hotel>> ListarTodosAsync(CancellationToken ct = default)
        => await _db.Hoteles.AsNoTracking().OrderBy(h => h.Nombre).ToListAsync(ct);

    public Task<Hotel?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
        => _db.Hoteles.FirstOrDefaultAsync(h => h.Id == id, ct);

    public Task AgregarAsync(Hotel hotel, CancellationToken ct = default)
        => _db.Hoteles.AddAsync(hotel, ct).AsTask();
}

internal sealed class EfEquipoRepository : IEquipoRepository
{
    private readonly ServiTecDbContext _db;

    public EfEquipoRepository(ServiTecDbContext db) => _db = db;

    public async Task<IReadOnlyList<Equipo>> ListarPorHotelAsync(int hotelId, CancellationToken ct = default)
        => await _db.Equipos.AsNoTracking()
            .Include(e => e.Hotel)
            .Where(e => e.HotelId == hotelId)
            .OrderBy(e => e.NumeroSerie)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Equipo>> ListarTodosConHotelAsync(CancellationToken ct = default)
        => await _db.Equipos.AsNoTracking()
            .Include(e => e.Hotel)
            .OrderBy(e => e.Hotel!.Nombre)
            .ThenBy(e => e.NumeroSerie)
            .ToListAsync(ct);

    public Task<Equipo?> ObtenerPorIdConHotelAsync(int id, CancellationToken ct = default)
        => _db.Equipos.Include(e => e.Hotel).FirstOrDefaultAsync(e => e.Id == id, ct);

    public Task<bool> ExisteNumeroSerieAsync(string numeroSerie, CancellationToken ct = default)
    {
        var normalizado = numeroSerie.Trim().ToUpperInvariant();
        return _db.Equipos.AsNoTracking().AnyAsync(e => e.NumeroSerie == normalizado, ct);
    }

    public Task AgregarAsync(Equipo equipo, CancellationToken ct = default)
        => _db.Equipos.AddAsync(equipo, ct).AsTask();
}

internal sealed class EfTecnicoRepository : ITecnicoRepository
{
    private readonly ServiTecDbContext _db;

    public EfTecnicoRepository(ServiTecDbContext db) => _db = db;

    public async Task<IReadOnlyList<Tecnico>> ListarActivosConCertificacionesAsync(CancellationToken ct = default)
        => await _db.Tecnicos.AsNoTracking()
            .Include(t => t.Certificaciones)
            .Where(t => t.Activo)
            .OrderBy(t => t.NombreCompleto)
            .ToListAsync(ct);

    public Task<Tecnico?> ObtenerPorIdConCertificacionesAsync(int id, CancellationToken ct = default)
        => _db.Tecnicos.Include(t => t.Certificaciones).FirstOrDefaultAsync(t => t.Id == id, ct);

    public Task AgregarAsync(Tecnico tecnico, CancellationToken ct = default)
        => _db.Tecnicos.AddAsync(tecnico, ct).AsTask();
}

internal sealed class EfRepuestoRepository : IRepuestoRepository
{
    private readonly ServiTecDbContext _db;

    public EfRepuestoRepository(ServiTecDbContext db) => _db = db;

    public async Task<IReadOnlyList<Repuesto>> ListarTodosAsync(CancellationToken ct = default)
        => await _db.Repuestos.AsNoTracking().OrderBy(r => r.Nombre).ToListAsync(ct);

    public async Task<IReadOnlyList<Repuesto>> ObtenerPorIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var listaIds = ids.Distinct().ToList();
        return await _db.Repuestos.Where(r => listaIds.Contains(r.Id)).ToListAsync(ct);
    }

    public Task AgregarAsync(Repuesto repuesto, CancellationToken ct = default)
        => _db.Repuestos.AddAsync(repuesto, ct).AsTask();
}

internal sealed class EfOrdenTrabajoRepository : IOrdenTrabajoRepository
{
    private readonly ServiTecDbContext _db;

    public EfOrdenTrabajoRepository(ServiTecDbContext db) => _db = db;

    public Task<OrdenTrabajo?> ObtenerPorIdConDetallesAsync(int id, CancellationToken ct = default)
        => _db.OrdenesTrabajo
            .Include(o => o.Equipo!)
                .ThenInclude(e => e.Hotel)
            .Include(o => o.Tecnico!)
                .ThenInclude(t => t.Certificaciones)
            .Include(o => o.RepuestosUsados)
                .ThenInclude(or => or.Repuesto)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    public Task<bool> ExisteCodigoAsync(string codigoOrden, CancellationToken ct = default)
        => _db.OrdenesTrabajo.AsNoTracking().AnyAsync(o => o.CodigoOrden == codigoOrden, ct);

    public Task AgregarAsync(OrdenTrabajo orden, CancellationToken ct = default)
        => _db.OrdenesTrabajo.AddAsync(orden, ct).AsTask();
}

internal sealed class EfNotificacionHotelRepository : INotificacionHotelRepository
{
    private readonly ServiTecDbContext _db;

    public EfNotificacionHotelRepository(ServiTecDbContext db) => _db = db;

    public async Task<IReadOnlyList<NotificacionHotel>> ListarRecientesAsync(int maximo = 20, CancellationToken ct = default)
        => await _db.NotificacionesHoteles.AsNoTracking()
            .OrderByDescending(n => n.FechaEnvio)
            .Take(maximo)
            .ToListAsync(ct);

    public Task AgregarAsync(NotificacionHotel notificacion, CancellationToken ct = default)
        => _db.NotificacionesHoteles.AddAsync(notificacion, ct).AsTask();
}
