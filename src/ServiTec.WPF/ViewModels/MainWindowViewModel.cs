using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ServiTec.WPF.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    public MainWindowViewModel(
        OrdenesTrabajoViewModel ordenesVm,
        EquiposViewModel equiposVm,
        ReportesViewModel reportesVm)
    {
        OrdenesVm = ordenesVm;
        EquiposVm = equiposVm;
        ReportesVm = reportesVm;
        _vistaActual = ordenesVm;
    }

    public OrdenesTrabajoViewModel OrdenesVm { get; }
    public EquiposViewModel EquiposVm { get; }
    public ReportesViewModel ReportesVm { get; }

    [ObservableProperty]
    private ObservableObject _vistaActual;

    [ObservableProperty]
    private string _tituloSeccionActual = "Centro de Órdenes de Trabajo";

    public Task InicializarAsync()
        => OrdenesVm.CargarDatosCommand.ExecuteAsync(null);

    [RelayCommand]
    private async Task MostrarOrdenesAsync()
    {
        VistaActual = OrdenesVm;
        TituloSeccionActual = "Centro de Órdenes de Trabajo";
        await OrdenesVm.CargarDatosCommand.ExecuteAsync(null);
    }

    [RelayCommand]
    private async Task MostrarEquiposAsync()
    {
        VistaActual = EquiposVm;
        TituloSeccionActual = "Equipos por Hotel y Mantenimiento Preventivo";
        await EquiposVm.CargarDatosCommand.ExecuteAsync(null);
    }

    [RelayCommand]
    private async Task MostrarReportesAsync()
    {
        VistaActual = ReportesVm;
        TituloSeccionActual = "Reportes Gerenciales de Fin de Mes";
        await ReportesVm.CargarReportesCommand.ExecuteAsync(null);
    }
}
