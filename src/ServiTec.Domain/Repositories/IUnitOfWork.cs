namespace ServiTec.Domain.Repositories;

/// <summary>
/// Unidad de trabajo acotada a una operación de negocio. Encapsula el ciclo de vida del contexto de datos.
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    IHotelRepository Hoteles { get; }
    IEquipoRepository Equipos { get; }
    ITecnicoRepository Tecnicos { get; }
    IRepuestoRepository Repuestos { get; }
    IOrdenTrabajoRepository Ordenes { get; }
    INotificacionHotelRepository Notificaciones { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

/// <summary>
/// Fábrica que crea unidades de trabajo cortas e independientes para cada operación asíncrona.
/// </summary>
public interface IUnitOfWorkFactory
{
    Task<IUnitOfWork> CreateAsync(CancellationToken ct = default);
}
