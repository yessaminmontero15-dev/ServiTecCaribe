using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.Domain.Exceptions;
using ServiTec.WPF.Services;

namespace ServiTec.WPF.ViewModels;

public partial class EquiposViewModel : ObservableObject
{
    private readonly IEquipoService _equipoService;
    private readonly IDialogService _dialogService;

    public EquiposViewModel(IEquipoService equipoService, IDialogService dialogService)
    {
        _equipoService = equipoService;
        _dialogService = dialogService;
    }

    public ObservableCollection<HotelDto> Hoteles { get; } = new();
    public ObservableCollection<EquipoResumenDto> Equipos { get; } = new();

    public IReadOnlyList<TipoEquipoRegistro> TiposEquipo { get; } = Enum.GetValues<TipoEquipoRegistro>();

    [ObservableProperty]
    private bool _estaCargando;

    [ObservableProperty]
    private string _mensajeEstado = "Listo";

    [ObservableProperty]
    private HotelDto? _hotelFiltro;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(TrasladarAlTallerCommand))]
    [NotifyCanExecuteChangedFor(nameof(RetornarAlHotelCommand))]
    [NotifyPropertyChangedFor(nameof(PuedeTrasladarAlTaller))]
    [NotifyPropertyChangedFor(nameof(PuedeRetornarAlHotel))]
    private EquipoResumenDto? _equipoSeleccionado;

    // Formulario de registro
    [ObservableProperty]
    private HotelDto? _hotelNuevoEquipo;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EtiquetaParametroEspecifico))]
    private TipoEquipoRegistro _tipoNuevoEquipo = TipoEquipoRegistro.AireAcondicionado;

    [ObservableProperty]
    private string _numeroSerie = string.Empty;

    [ObservableProperty]
    private string _marca = string.Empty;

    [ObservableProperty]
    private string _ubicacionHotel = string.Empty;

    [ObservableProperty]
    private DateTime _fechaInstalacion = DateTime.Today;

    [ObservableProperty]
    private string _valorParametroTexto = "24000";

    [ObservableProperty]
    private string _motivoTraslado = string.Empty;

    public string EtiquetaParametroEspecifico => TipoNuevoEquipo switch
    {
        TipoEquipoRegistro.AireAcondicionado => "Capacidad (BTU)",
        TipoEquipoRegistro.Caldera => "Presión máxima (bar)",
        TipoEquipoRegistro.Ascensor => "Número de paradas",
        TipoEquipoRegistro.CamaraFrigorifica => "Temp. objetivo (°C)",
        TipoEquipoRegistro.PlantaElectrica => "Potencia (kVA)",
        _ => "Valor específico"
    };

    public bool PuedeTrasladarAlTaller => EquipoSeleccionado is { EsTrasladable: true, EstaEnTaller: false };
    public bool PuedeRetornarAlHotel => EquipoSeleccionado is { EsTrasladable: true, EstaEnTaller: true };

    [RelayCommand]
    private async Task CargarDatosAsync(CancellationToken ct)
    {
        if (EstaCargando) return;
        EstaCargando = true;
        MensajeEstado = "Cargando hoteles y equipos...";

        try
        {
            var hoteles = await _equipoService.ListarHotelesAsync(ct);
            Hoteles.Clear();
            foreach (var h in hoteles) Hoteles.Add(h);
            HotelNuevoEquipo ??= Hoteles.FirstOrDefault();

            var equipos = await _equipoService.ListarEquiposPorHotelAsync(HotelFiltro?.Id, ct);
            Equipos.Clear();
            foreach (var e in equipos) Equipos.Add(e);

            MensajeEstado = $"{Equipos.Count} equipos mostrados.";
        }
        catch (Exception ex)
        {
            _dialogService.MostrarError("Error al cargar equipos", ex.Message);
        }
        finally
        {
            EstaCargando = false;
        }
    }

    [RelayCommand]
    private async Task FiltrarPorHotelAsync(CancellationToken ct)
    {
        EstaCargando = true;
        try
        {
            var equipos = await _equipoService.ListarEquiposPorHotelAsync(HotelFiltro?.Id, ct);
            Equipos.Clear();
            foreach (var e in equipos) Equipos.Add(e);
            MensajeEstado = $"{Equipos.Count} equipos encontrados.";
        }
        finally
        {
            EstaCargando = false;
        }
    }

    [RelayCommand]
    private async Task LimpiarFiltroHotelAsync(CancellationToken ct)
    {
        HotelFiltro = null;
        await FiltrarPorHotelAsync(ct);
    }

    [RelayCommand]
    private async Task RegistrarEquipoAsync(CancellationToken ct)
    {
        if (HotelNuevoEquipo is null)
        {
            _dialogService.MostrarError("Validación", "Seleccione un hotel.");
            return;
        }

        if (!decimal.TryParse(ValorParametroTexto, NumberStyles.Number, CultureInfo.InvariantCulture, out var valor) &&
            !decimal.TryParse(ValorParametroTexto, NumberStyles.Number, CultureInfo.CurrentCulture, out valor))
        {
            _dialogService.MostrarError("Formato inválido", $"Ingrese un valor numérico válido para {EtiquetaParametroEspecifico}.");
            return;
        }

        try
        {
            EstaCargando = true;
            var creado = await _equipoService.RegistrarEquipoAsync(
                new CrearEquipoCommand(
                    HotelNuevoEquipo.Id,
                    TipoNuevoEquipo,
                    NumeroSerie,
                    Marca,
                    UbicacionHotel,
                    FechaInstalacion,
                    valor),
                ct);

            NumeroSerie = string.Empty;
            Marca = string.Empty;
            UbicacionHotel = string.Empty;

            await FiltrarPorHotelAsync(ct);
            EquipoSeleccionado = Equipos.FirstOrDefault(e => e.Id == creado.Id);
            MensajeEstado = $"Equipo {creado.NumeroSerie} ({creado.TipoEquipo}) registrado.";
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

    [RelayCommand(CanExecute = nameof(PuedeTrasladarAlTaller))]
    private async Task TrasladarAlTallerAsync(CancellationToken ct)
    {
        if (EquipoSeleccionado is null) return;

        try
        {
            EstaCargando = true;
            var id = EquipoSeleccionado.Id;
            await _equipoService.TrasladarAlTallerAsync(id, MotivoTraslado, ct);
            MotivoTraslado = string.Empty;
            await FiltrarPorHotelAsync(ct);
            EquipoSeleccionado = Equipos.FirstOrDefault(e => e.Id == id);
            MensajeEstado = "Equipo trasladado al taller.";
        }
        catch (ReglaNegocioException ex)
        {
            _dialogService.MostrarError("Traslado no permitido", ex.Message);
        }
        finally
        {
            EstaCargando = false;
        }
    }

    [RelayCommand(CanExecute = nameof(PuedeRetornarAlHotel))]
    private async Task RetornarAlHotelAsync(CancellationToken ct)
    {
        if (EquipoSeleccionado is null) return;

        try
        {
            EstaCargando = true;
            var id = EquipoSeleccionado.Id;
            await _equipoService.RetornarAlHotelAsync(id, ct);
            await FiltrarPorHotelAsync(ct);
            EquipoSeleccionado = Equipos.FirstOrDefault(e => e.Id == id);
            MensajeEstado = "Equipo retornado al hotel.";
        }
        catch (ReglaNegocioException ex)
        {
            _dialogService.MostrarError("Operación no permitida", ex.Message);
        }
        finally
        {
            EstaCargando = false;
        }
    }
}
