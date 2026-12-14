using ServiTec.Domain.Entities;

namespace ServiTec.Domain.Repositories;

public interface IHotelRepository
{
    Task<IReadOnlyList<Hotel>> ListarTodosAsync(CancellationToken ct = default);
    Task<Hotel?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task AgregarAsync(Hotel hotel, CancellationToken ct = default);
}

public interface IEquipoRepository
{
    Task<IReadOnlyList<Equipo>> ListarPorHotelAsync(int hotelId, CancellationToken ct = default);
    Task<IReadOnlyList<Equipo>> ListarTodosConHotelAsync(CancellationToken ct = default);
    Task<Equipo?> ObtenerPorIdConHotelAsync(int id, CancellationToken ct = default);
    Task<bool> ExisteNumeroSerieAsync(string numeroSerie, CancellationToken ct = default);
    Task AgregarAsync(Equipo equipo, CancellationToken ct = default);
}

public interface ITecnicoRepository
{
    Task<IReadOnlyList<Tecnico>> ListarActivosConCertificacionesAsync(CancellationToken ct = default);
    Task<Tecnico?> ObtenerPorIdConCertificacionesAsync(int id, CancellationToken ct = default);
    Task AgregarAsync(Tecnico tecnico, CancellationToken ct = default);
}

public interface IRepuestoRepository
{
    Task<IReadOnlyList<Repuesto>> ListarTodosAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Repuesto>> ObtenerPorIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);
    Task AgregarAsync(Repuesto repuesto, CancellationToken ct = default);
}

public interface IOrdenTrabajoRepository
{
    Task<OrdenTrabajo?> ObtenerPorIdConDetallesAsync(int id, CancellationToken ct = default);
    Task<bool> ExisteCodigoAsync(string codigoOrden, CancellationToken ct = default);
    Task AgregarAsync(OrdenTrabajo orden, CancellationToken ct = default);
}

public interface INotificacionHotelRepository
{
    Task<IReadOnlyList<NotificacionHotel>> ListarRecientesAsync(int maximo = 20, CancellationToken ct = default);
    Task AgregarAsync(NotificacionHotel notificacion, CancellationToken ct = default);
}
