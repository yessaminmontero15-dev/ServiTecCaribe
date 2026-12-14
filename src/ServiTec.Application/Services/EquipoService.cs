using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.Domain.Entities;
using ServiTec.Domain.Enums;
using ServiTec.Domain.Exceptions;
using ServiTec.Domain.Interfaces;
using ServiTec.Domain.Repositories;

namespace ServiTec.Application.Services;

public sealed class EquipoService : IEquipoService
{
    private readonly IUnitOfWorkFactory _uowFactory;
    private readonly IConsultasLecturaRepository _consultas;

    public EquipoService(IUnitOfWorkFactory uowFactory, IConsultasLecturaRepository consultas)
    {
        _uowFactory = uowFactory;
        _consultas = consultas;
    }

    public Task<IReadOnlyList<HotelDto>> ListarHotelesAsync(CancellationToken ct = default)
        => _consultas.ListarHotelesAsync(ct);

    public Task<IReadOnlyList<EquipoResumenDto>> ListarEquiposPorHotelAsync(int? hotelId, CancellationToken ct = default)
        => _consultas.ListarEquiposPorHotelAsync(hotelId, ct);

    public async Task<EquipoResumenDto> RegistrarEquipoAsync(CrearEquipoCommand command, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        await using var uow = await _uowFactory.CreateAsync(ct);

        var hotel = await uow.Hoteles.ObtenerPorIdAsync(command.HotelId, ct)
            ?? throw new ReglaNegocioException($"No existe el hotel con Id {command.HotelId}.");

        if (await uow.Equipos.ExisteNumeroSerieAsync(command.NumeroSerie, ct))
            throw new ReglaNegocioException($"Ya existe un equipo registrado con el número de serie '{command.NumeroSerie}'.");

        Equipo equipo = command.TipoEquipo switch
        {
            TipoEquipoRegistro.AireAcondicionado => new AireAcondicionado(
                hotel.Id, command.NumeroSerie, command.Marca, command.UbicacionHotel,
                command.FechaInstalacion, (int)command.ValorParametroEspecifico),
            TipoEquipoRegistro.Caldera => new Caldera(
                hotel.Id, command.NumeroSerie, command.Marca, command.UbicacionHotel,
                command.FechaInstalacion, command.ValorParametroEspecifico),
            TipoEquipoRegistro.Ascensor => new Ascensor(
                hotel.Id, command.NumeroSerie, command.Marca, command.UbicacionHotel,
                command.FechaInstalacion, (int)command.ValorParametroEspecifico),
            TipoEquipoRegistro.CamaraFrigorifica => new CamaraFrigorifica(
                hotel.Id, command.NumeroSerie, command.Marca, command.UbicacionHotel,
                command.FechaInstalacion, command.ValorParametroEspecifico),
            TipoEquipoRegistro.PlantaElectrica => new PlantaElectrica(
                hotel.Id, command.NumeroSerie, command.Marca, command.UbicacionHotel,
                command.FechaInstalacion, command.ValorParametroEspecifico),
            _ => throw new ReglaNegocioException("Tipo de equipo no soportado.")
        };

        await uow.Equipos.AgregarAsync(equipo, ct);
        await uow.SaveChangesAsync(ct);

        return MapearResumen(equipo, hotel.Nombre);
    }

    public async Task TrasladarAlTallerAsync(int equipoId, string motivo, CancellationToken ct = default)
    {
        await using var uow = await _uowFactory.CreateAsync(ct);

        var equipo = await uow.Equipos.ObtenerPorIdConHotelAsync(equipoId, ct)
            ?? throw new ReglaNegocioException($"No existe el equipo con Id {equipoId}.");

        if (equipo is not ITrasladableAlTaller trasladable)
            throw new ReglaNegocioException(
                $"El equipo '{equipo.TipoEquipoNombre}' ({equipo.NumeroSerie}) no puede trasladarse al taller.");

        trasladable.TrasladarAlTaller(motivo);
        await uow.SaveChangesAsync(ct);
    }

    public async Task RetornarAlHotelAsync(int equipoId, CancellationToken ct = default)
    {
        await using var uow = await _uowFactory.CreateAsync(ct);

        var equipo = await uow.Equipos.ObtenerPorIdConHotelAsync(equipoId, ct)
            ?? throw new ReglaNegocioException($"No existe el equipo con Id {equipoId}.");

        if (equipo is not ITrasladableAlTaller trasladable)
            throw new ReglaNegocioException(
                $"El equipo '{equipo.TipoEquipoNombre}' ({equipo.NumeroSerie}) no admite traslados.");

        trasladable.RetornarAlHotel();
        await uow.SaveChangesAsync(ct);
    }

    public static EquipoResumenDto MapearResumen(Equipo equipo, string hotelNombre)
    {
        var trasladable = equipo as ITrasladableAlTaller;
        var cert = equipo as IRequiereCertificacion;
        var temp = equipo as IRegistraTemperatura;

        return new EquipoResumenDto(
            equipo.Id,
            equipo.HotelId,
            hotelNombre,
            equipo.TipoEquipoNombre,
            equipo.NumeroSerie,
            equipo.Marca,
            equipo.UbicacionHotel,
            equipo.FechaInstalacion,
            equipo.FechaUltimoMantenimiento,
            equipo.ObtenerProximoMantenimientoProgramado(),
            equipo.ObtenerEspecificacionTecnica(),
            trasladable is not null,
            trasladable?.UbicacionOperativa == UbicacionOperativaEquipo.EnTaller,
            trasladable?.MotivoTrasladoActual,
            cert is not null,
            cert?.CodigoCertificacionRequerida,
            temp is not null,
            temp?.UltimaTemperaturaRegistrada);
    }
}
