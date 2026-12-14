using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.Domain.Enums;
using ServiTec.Domain.Exceptions;
using ServiTec.WPF.Services;

namespace ServiTec.WPF.ViewModels;

public sealed record RepuestoEnCierreItem(int RepuestoId, string Nombre, int Cantidad, decimal PrecioUnitario)
{
    public decimal Subtotal => Cantidad * PrecioUnitario;
}

public partial class OrdenesTrabajoViewModel : ObservableObject
{
    private readonly IOrdenTrabajoService _ordenService;
    private readonly IEquipoService _equipoService;
    private readonly IDialogService _dialogService;

    public OrdenesTrabajoViewModel(
        IOrdenTrabajoService ordenService,
        IEquipoService equipoService,
        IDialogService dialogService)
    {
        _ordenService = ordenService;
        _equipoService = equipoService;
        _dialogService = dialogService;
    }

    public ObservableCollection<OrdenTrabajoResumenDto> Ordenes { get; } = new();
    public ObservableCollection<HotelDto> Hoteles { get; } = new();
    public ObservableCollection<EquipoResumenDto> EquiposDisponibles { get; } = new();
    public ObservableCollection<TecnicoDto> TecnicosActivos { get; } = new();
    public ObservableCollection<RepuestoDto> RepuestosDisponibles { get; } = new();
    public ObservableCollection<RepuestoEnCierreItem> RepuestosParaCierre { get; } = new();
    public ObservableCollection<NotificacionHotelDto> NotificacionesRecientes { get; } = new();

    public IReadOnlyList<EstadoOrden?> EstadosFiltro { get; } =
        [null, EstadoOrden.Abierta, EstadoOrden.Asignada, EstadoOrden.EnProceso, EstadoOrden.Cerrada];

    public IReadOnlyList<TipoMantenimiento> TiposMantenimiento { get; } =
        [TipoMantenimiento.Preventivo, TipoMantenimiento.Correctivo];

    [ObservableProperty]
    private bool _estaCargando;

    [ObservableProperty]
    private string _mensajeEstado = "Listo";

    [ObservableProperty]
    private EstadoOrden? _filtroEstado;

    [ObservableProperty]
    private HotelDto? _filtroHotel;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AsignarTecnicoCommand))]
    [NotifyCanExecuteChangedFor(nameof(IniciarOrdenCommand))]
    [NotifyCanExecuteChangedFor(nameof(CerrarOrdenCommand))]
    [NotifyPropertyChangedFor(nameof(PuedeAsignar))]
    [NotifyPropertyChangedFor(nameof(PuedeIniciar))]
    [NotifyPropertyChangedFor(nameof(PuedeCerrar))]
    [NotifyPropertyChangedFor(nameof(RequiereTemperaturaCierre))]
    private OrdenTrabajoResumenDto? _ordenSeleccionada;

    // Campos para nueva orden
    [ObservableProperty]
    private EquipoResumenDto? _equipoNuevaOrden;

    [ObservableProperty]
    private TipoMantenimiento _tipoNuevaOrden = TipoMantenimiento.Correctivo;

    [ObservableProperty]
    private string _descripcionNuevaOrden = string.Empty;

    [ObservableProperty]
    private DateTime _fechaLimiteNuevaOrden = DateTime.Today.AddDays(3);

    // Campos para asignación y cierre
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AsignarTecnicoCommand))]
    private TecnicoDto? _tecnicoSeleccionado;

    [ObservableProperty]
    private string _horasTrabajadasTexto = "2.0";

    [ObservableProperty]
    private string _temperaturaCierreTexto = string.Empty;

    [ObservableProperty]
    private string _notasCierreTexto = string.Empty;

    [ObservableProperty]
    private RepuestoDto? _repuestoSeleccionado;

    [ObservableProperty]
    private int _cantidadRepuesto = 1;

    public bool PuedeAsignar => OrdenSeleccionada?.Estado == EstadoOrden.Abierta;
    public bool PuedeIniciar => OrdenSeleccionada?.Estado == EstadoOrden.Asignada;
    public bool PuedeCerrar => OrdenSeleccionada?.Estado == EstadoOrden.EnProceso;
    public bool RequiereTemperaturaCierre => OrdenSeleccionada?.RequiereTemperaturaAlCerrar == true;

    [RelayCommand]
    private async Task CargarDatosAsync(CancellationToken ct)
    {
        if (EstaCargando) return;
        EstaCargando = true;
        MensajeEstado = "Cargando órdenes de trabajo...";

        try
        {
            var hotelesTask = _equipoService.ListarHotelesAsync(ct);
            var equiposTask = _equipoService.ListarEquiposPorHotelAsync(null, ct);
            var tecnicosTask = _ordenService.ListarTecnicosActivosAsync(ct);
            var repuestosTask = _ordenService.ListarRepuestosAsync(ct);
            var ordenesTask = _ordenService.ListarOrdenesAsync(FiltroEstado, FiltroHotel?.Id, ct);
            var notifTask = _ordenService.ListarNotificacionesRecientesAsync(ct);

            await Task.WhenAll(hotelesTask, equiposTask, tecnicosTask, repuestosTask, ordenesTask, notifTask);

            ReemplazarColeccion(Hoteles, await hotelesTask);
            ReemplazarColeccion(EquiposDisponibles, await equiposTask);
            ReemplazarColeccion(TecnicosActivos, await tecnicosTask);
            ReemplazarColeccion(RepuestosDisponibles, await repuestosTask);
            ReemplazarColeccion(Ordenes, await ordenesTask);
            ReemplazarColeccion(NotificacionesRecientes, await notifTask);

            EquipoNuevaOrden ??= EquiposDisponibles.FirstOrDefault();
            TecnicoSeleccionado ??= TecnicosActivos.FirstOrDefault();
            RepuestoSeleccionado ??= RepuestosDisponibles.FirstOrDefault();

            MensajeEstado = $"{Ordenes.Count} órdenes cargadas.";
        }
        catch (Exception ex)
        {
            _dialogService.MostrarError("Error al cargar órdenes", ex.Message);
            MensajeEstado = "Error al cargar datos.";
        }
        finally
        {
            EstaCargando = false;
        }
    }

    [RelayCommand]
    private async Task AplicarFiltrosAsync(CancellationToken ct)
    {
        EstaCargando = true;
        try
        {
            var ordenes = await _ordenService.ListarOrdenesAsync(FiltroEstado, FiltroHotel?.Id, ct);
            ReemplazarColeccion(Ordenes, ordenes);
            MensajeEstado = $"Filtro aplicado: {Ordenes.Count} órdenes.";
        }
        catch (Exception ex)
        {
            _dialogService.MostrarError("Error al filtrar", ex.Message);
        }
        finally
        {
            EstaCargando = false;
        }
    }

    [RelayCommand]
    private async Task LimpiarFiltrosAsync(CancellationToken ct)
    {
        FiltroEstado = null;
        FiltroHotel = null;
        await AplicarFiltrosAsync(ct);
    }

    [RelayCommand]
    private async Task CrearOrdenAsync(CancellationToken ct)
    {
        if (EquipoNuevaOrden is null)
        {
            _dialogService.MostrarError("Validación", "Seleccione un equipo para crear la orden.");
            return;
        }

        try
        {
            EstaCargando = true;
            var creada = await _ordenService.CrearOrdenAsync(
                new CrearOrdenTrabajoCommand(
                    EquipoNuevaOrden.Id,
                    TipoNuevaOrden,
                    DescripcionNuevaOrden,
                    FechaLimiteNuevaOrden),
                ct);

            DescripcionNuevaOrden = string.Empty;
            await AplicarFiltrosAsync(ct);
            OrdenSeleccionada = Ordenes.FirstOrDefault(o => o.Id == creada.Id);
            MensajeEstado = $"Orden {creada.CodigoOrden} creada con prioridad {creada.Prioridad}.";
        }
        catch (ReglaNegocioException ex)
        {
            _dialogService.MostrarError("Regla de negocio", ex.Message);
        }
        catch (Exception ex)
        {
            _dialogService.MostrarError("Error inesperado", ex.Message);
        }
        finally
        {
            EstaCargando = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanAsignarTecnico))]
    private async Task AsignarTecnicoAsync(CancellationToken ct)
    {
        if (OrdenSeleccionada is null || TecnicoSeleccionado is null) return;

        try
        {
            EstaCargando = true;
            await _ordenService.AsignarTecnicoAsync(OrdenSeleccionada.Id, TecnicoSeleccionado.Id, ct);
            var id = OrdenSeleccionada.Id;
            await AplicarFiltrosAsync(ct);
            OrdenSeleccionada = Ordenes.FirstOrDefault(o => o.Id == id);
            MensajeEstado = $"Técnico {TecnicoSeleccionado.NombreCompleto} asignado.";
        }
        catch (ReglaNegocioException ex)
        {
            _dialogService.MostrarError("Validación de certificación / estado", ex.Message);
        }
        finally
        {
            EstaCargando = false;
        }
    }

    private bool CanAsignarTecnico() => PuedeAsignar && TecnicoSeleccionado is not null;

    [RelayCommand(CanExecute = nameof(PuedeIniciar))]
    private async Task IniciarOrdenAsync(CancellationToken ct)
    {
        if (OrdenSeleccionada is null) return;

        try
        {
            EstaCargando = true;
            var id = OrdenSeleccionada.Id;
            await _ordenService.IniciarOrdenAsync(id, ct);
            await AplicarFiltrosAsync(ct);
            OrdenSeleccionada = Ordenes.FirstOrDefault(o => o.Id == id);
            MensajeEstado = "Orden iniciada (EnProceso).";
        }
        catch (ReglaNegocioException ex)
        {
            _dialogService.MostrarError("Regla de negocio", ex.Message);
        }
        finally
        {
            EstaCargando = false;
        }
    }

    [RelayCommand]
    private void AgregarRepuestoAlCierre()
    {
        if (RepuestoSeleccionado is null || CantidadRepuesto <= 0) return;

        var existente = RepuestosParaCierre.FirstOrDefault(r => r.RepuestoId == RepuestoSeleccionado.Id);
        if (existente is not null)
        {
            RepuestosParaCierre.Remove(existente);
            RepuestosParaCierre.Add(existente with { Cantidad = existente.Cantidad + CantidadRepuesto });
        }
        else
        {
            RepuestosParaCierre.Add(new RepuestoEnCierreItem(
                RepuestoSeleccionado.Id,
                RepuestoSeleccionado.Nombre,
                CantidadRepuesto,
                RepuestoSeleccionado.PrecioUnitario));
        }

        CantidadRepuesto = 1;
    }

    [RelayCommand]
    private void QuitarRepuestoDelCierre(RepuestoEnCierreItem? item)
    {
        if (item is not null)
            RepuestosParaCierre.Remove(item);
    }

    [RelayCommand(CanExecute = nameof(PuedeCerrar))]
    private async Task CerrarOrdenAsync(CancellationToken ct)
    {
        if (OrdenSeleccionada is null) return;

        if (!decimal.TryParse(HorasTrabajadasTexto, NumberStyles.Number, CultureInfo.InvariantCulture, out var horas) &&
            !decimal.TryParse(HorasTrabajadasTexto, NumberStyles.Number, CultureInfo.CurrentCulture, out horas))
        {
            _dialogService.MostrarError("Formato inválido", "Ingrese un número válido de horas trabajadas.");
            return;
        }

        decimal? temperatura = null;
        if (!string.IsNullOrWhiteSpace(TemperaturaCierreTexto))
        {
            if (!decimal.TryParse(TemperaturaCierreTexto, NumberStyles.Number, CultureInfo.InvariantCulture, out var tempParsed) &&
                !decimal.TryParse(TemperaturaCierreTexto, NumberStyles.Number, CultureInfo.CurrentCulture, out tempParsed))
            {
                _dialogService.MostrarError("Formato inválido", "Ingrese una temperatura numérica válida.");
                return;
            }
            temperatura = tempParsed;
        }

        try
        {
            EstaCargando = true;
            var id = OrdenSeleccionada.Id;
            var codigo = OrdenSeleccionada.CodigoOrden;

            var items = RepuestosParaCierre
                .Select(r => new ItemRepuestoUsadoCommand(r.RepuestoId, r.Cantidad))
                .ToList();

            await _ordenService.CerrarOrdenAsync(
                new CerrarOrdenCommand(id, horas, items, temperatura, NotasCierreTexto),
                ct);

            RepuestosParaCierre.Clear();
            TemperaturaCierreTexto = string.Empty;
            NotasCierreTexto = string.Empty;

            await CargarDatosAsync(ct);
            OrdenSeleccionada = Ordenes.FirstOrDefault(o => o.Id == id);
            MensajeEstado = $"Orden {codigo} cerrada, inventario actualizado y hotel notificado.";
            _dialogService.MostrarInfo("Orden cerrada", MensajeEstado);
        }
        catch (ReglaNegocioException ex)
        {
            _dialogService.MostrarError("Validación al cerrar orden", ex.Message);
        }
        catch (Exception ex)
        {
            _dialogService.MostrarError("Error al cerrar", ex.Message);
        }
        finally
        {
            EstaCargando = false;
        }
    }

    private static void ReemplazarColeccion<T>(ObservableCollection<T> destino, IEnumerable<T> origen)
    {
        destino.Clear();
        foreach (var item in origen)
            destino.Add(item);
    }
}
