using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.Domain.Enums;
using ServiTec.WPF.Services;
using ServiTec.WPF.ViewModels;

namespace ServiTec.Tests;

public class ViewModelsTests
{
    private sealed class FakeDialogService : IDialogService
    {
        public string? UltimoError { get; private set; }
        public string? UltimaInfo { get; private set; }

        public void MostrarInfo(string titulo, string mensaje) => UltimaInfo = mensaje;
        public void MostrarError(string titulo, string mensaje) => UltimoError = mensaje;
    }

    private sealed class FakeEquipoService : IEquipoService
    {
        public Task<IReadOnlyList<HotelDto>> ListarHotelesAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<HotelDto>>(
            [
                new HotelDto(1, "Hotel Caribe", "Punta Cana", "info@caribe.do", TipoContrato.Premium)
            ]);

        public Task<IReadOnlyList<EquipoResumenDto>> ListarEquiposPorHotelAsync(int? hotelId, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<EquipoResumenDto>>(
            [
                new EquipoResumenDto(1, 1, "Hotel Caribe", "Aire Acondicionado", "AC-100", "Carrier", "Lobby",
                    DateTime.Today.AddMonths(-3), null, DateTime.Today, "24,000 BTU",
                    true, false, null, false, null, false, null)
            ]);

        public Task<EquipoResumenDto> RegistrarEquipoAsync(CrearEquipoCommand command, CancellationToken ct = default)
            => throw new NotImplementedException();

        public Task TrasladarAlTallerAsync(int equipoId, string motivo, CancellationToken ct = default)
            => Task.CompletedTask;

        public Task RetornarAlHotelAsync(int equipoId, CancellationToken ct = default)
            => Task.CompletedTask;
    }

    private sealed class FakeOrdenService : IOrdenTrabajoService
    {
        public Task<IReadOnlyList<OrdenTrabajoResumenDto>> ListarOrdenesAsync(EstadoOrden? estado = null, int? hotelId = null, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<OrdenTrabajoResumenDto>>(
            [
                new OrdenTrabajoResumenDto(1, "OT-TEST-1", 1, "Aire Acondicionado", "AC-100", 1, "Hotel Caribe",
                    TipoContrato.Premium, null, null, TipoMantenimiento.Correctivo, EstadoOrden.Abierta,
                    PrioridadOrden.Alta, "Ruido en ventilador", DateTime.Today, DateTime.Today.AddDays(2),
                    null, 0, null, false, false)
            ]);

        public Task<IReadOnlyList<TecnicoDto>> ListarTecnicosActivosAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<TecnicoDto>>([new TecnicoDto(1, "Luis Mejía", "Clima", "809", true, [])]);

        public Task<IReadOnlyList<RepuestoDto>> ListarRepuestosAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<RepuestoDto>>([]);

        public Task<IReadOnlyList<NotificacionHotelDto>> ListarNotificacionesRecientesAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<NotificacionHotelDto>>([]);

        public Task<OrdenTrabajoResumenDto> CrearOrdenAsync(CrearOrdenTrabajoCommand command, CancellationToken ct = default)
            => throw new NotImplementedException();

        public Task AsignarTecnicoAsync(int ordenId, int tecnicoId, CancellationToken ct = default) => Task.CompletedTask;
        public Task IniciarOrdenAsync(int ordenId, CancellationToken ct = default) => Task.CompletedTask;
        public Task CerrarOrdenAsync(CerrarOrdenCommand command, CancellationToken ct = default) => Task.CompletedTask;
    }

    [Fact]
    public async Task OrdenesTrabajoViewModel_Carga_Y_Habilita_Comandos_Sin_UI()
    {
        var dialog = new FakeDialogService();
        var vm = new OrdenesTrabajoViewModel(new FakeOrdenService(), new FakeEquipoService(), dialog);

        await vm.CargarDatosCommand.ExecuteAsync(null);

        Assert.Single(vm.Ordenes);
        vm.OrdenSeleccionada = vm.Ordenes[0];

        Assert.True(vm.PuedeAsignar);
        Assert.False(vm.PuedeIniciar);
        Assert.False(vm.PuedeCerrar);
        Assert.True(vm.AsignarTecnicoCommand.CanExecute(null));
    }

    [Fact]
    public async Task EquiposViewModel_Carga_Y_Habilita_Traslado_Solo_Si_Es_Trasladable()
    {
        var dialog = new FakeDialogService();
        var vm = new EquiposViewModel(new FakeEquipoService(), dialog);

        await vm.CargarDatosCommand.ExecuteAsync(null);

        Assert.Single(vm.Equipos);
        vm.EquipoSeleccionado = vm.Equipos[0];

        Assert.True(vm.PuedeTrasladarAlTaller);
        Assert.False(vm.PuedeRetornarAlHotel);
        Assert.True(vm.TrasladarAlTallerCommand.CanExecute(null));
    }
}
