using ServiTec.Domain.Enums;

namespace ServiTec.Application.DTOs;

public sealed record HotelDto(
    int Id,
    string Nombre,
    string Direccion,
    string EmailContacto,
    TipoContrato Contrato);

public sealed record EquipoResumenDto(
    int Id,
    int HotelId,
    string HotelNombre,
    string TipoEquipo,
    string NumeroSerie,
    string Marca,
    string UbicacionHotel,
    DateTime FechaInstalacion,
    DateTime? FechaUltimoMantenimiento,
    DateTime ProximoMantenimiento,
    string EspecificacionTecnica,
    bool EsTrasladable,
    bool EstaEnTaller,
    string? MotivoTraslado,
    bool RequiereCertificacion,
    string? CertificacionRequerida,
    bool RegistraTemperatura,
    decimal? UltimaTemperatura);

public sealed record TecnicoDto(
    int Id,
    string NombreCompleto,
    string Especialidad,
    string Telefono,
    bool Activo,
    IReadOnlyList<string> CertificacionesVigentes);

public sealed record RepuestoDto(
    int Id,
    string Codigo,
    string Nombre,
    decimal PrecioUnitario,
    int StockActual,
    int StockMinimo);

public sealed record OrdenTrabajoResumenDto(
    int Id,
    string CodigoOrden,
    int EquipoId,
    string EquipoTipo,
    string EquipoSerie,
    int HotelId,
    string HotelNombre,
    TipoContrato ContratoHotel,
    int? TecnicoId,
    string? TecnicoNombre,
    TipoMantenimiento TipoMantenimiento,
    EstadoOrden Estado,
    PrioridadOrden Prioridad,
    string Descripcion,
    DateTime FechaCreacion,
    DateTime FechaLimite,
    DateTime? FechaCierre,
    decimal HorasTrabajadas,
    decimal? TemperaturaRegistrada,
    bool EstaVencida,
    bool RequiereTemperaturaAlCerrar);

public sealed record NotificacionHotelDto(
    int Id,
    string HotelNombre,
    string CodigoOrden,
    string DestinatarioEmail,
    string Asunto,
    string Mensaje,
    DateTime FechaEnvio);

public sealed record HorasPorTecnicoDto(
    int TecnicoId,
    string TecnicoNombre,
    string Especialidad,
    int OrdenesCerradas,
    decimal TotalHoras);

public sealed record EquipoConMasFallasDto(
    int EquipoId,
    string NumeroSerie,
    string TipoEquipo,
    string HotelNombre,
    int TotalFallas);

public sealed record CostoRepuestosPorHotelDto(
    int HotelId,
    string HotelNombre,
    TipoContrato Contrato,
    int CantidadOrdenesConRepuestos,
    int TotalUnidadesUsadas,
    decimal CostoTotalRepuestos);

public sealed record OrdenVencidaDto(
    int OrdenId,
    string CodigoOrden,
    string HotelNombre,
    string EquipoTipo,
    string EquipoSerie,
    string? TecnicoNombre,
    PrioridadOrden Prioridad,
    EstadoOrden Estado,
    DateTime FechaLimite,
    int DiasAtraso);
