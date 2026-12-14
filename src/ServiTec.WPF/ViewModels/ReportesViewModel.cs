using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.WPF.Services;

namespace ServiTec.WPF.ViewModels;

public partial class ReportesViewModel : ObservableObject
{
    private readonly IReporteService _reporteService;
    private readonly IDialogService _dialogService;

    public ReportesViewModel(IReporteService reporteService, IDialogService dialogService)
    {
        _reporteService = reporteService;
        _dialogService = dialogService;
    }

    public ObservableCollection<HorasPorTecnicoDto> HorasPorTecnico { get; } = new();
    public ObservableCollection<EquipoConMasFallasDto> EquiposConMasFallas { get; } = new();
    public ObservableCollection<CostoRepuestosPorHotelDto> CostoRepuestosEfCore { get; } = new();
    public ObservableCollection<CostoRepuestosPorHotelDto> CostoRepuestosAdoNet { get; } = new();
    public ObservableCollection<OrdenVencidaDto> OrdenesVencidas { get; } = new();

    [ObservableProperty]
    private bool _estaCargando;

    [ObservableProperty]
    private DateTime? _fechaDesde;

    [ObservableProperty]
    private DateTime? _fechaHasta;

    [ObservableProperty]
    private string _resumenEjecucion = "Listo para consultar reportes.";

    [RelayCommand]
    private async Task CargarReportesAsync(CancellationToken ct)
    {
        if (EstaCargando) return;
        EstaCargando = true;
        ResumenEjecucion = "Ejecutando consultas LINQ y ADO.NET en SQLite...";

        try
        {
            var horasTask = _reporteService.ObtenerHorasPorTecnicoAsync(FechaDesde, FechaHasta, ct);
            var fallasTask = _reporteService.ObtenerEquiposConMasFallasAsync(20, ct);
            var costoEfTask = _reporteService.ObtenerCostoRepuestosPorHotelEfCoreAsync(FechaDesde, FechaHasta, ct);
            var costoAdoTask = _reporteService.ObtenerCostoRepuestosPorHotelAdoAsync(FechaDesde, FechaHasta, ct);
            var vencidasTask = _reporteService.ObtenerOrdenesVencidasAsync(DateTime.Now, ct);

            await Task.WhenAll(horasTask, fallasTask, costoEfTask, costoAdoTask, vencidasTask);

            Reemplazar(HorasPorTecnico, await horasTask);
            Reemplazar(EquiposConMasFallas, await fallasTask);
            Reemplazar(CostoRepuestosEfCore, await costoEfTask);
            Reemplazar(CostoRepuestosAdoNet, await costoAdoTask);
            Reemplazar(OrdenesVencidas, await vencidasTask);

            ResumenEjecucion =
                $"Actualizado: {HorasPorTecnico.Count} técnicos, {EquiposConMasFallas.Count} equipos con fallas, " +
                $"{CostoRepuestosEfCore.Count} hoteles facturados, {OrdenesVencidas.Count} órdenes vencidas.";
        }
        catch (Exception ex)
        {
            _dialogService.MostrarError("Error al generar reportes", ex.Message);
            ResumenEjecucion = "Error al generar reportes.";
        }
        finally
        {
            EstaCargando = false;
        }
    }

    private static void Reemplazar<T>(ObservableCollection<T> destino, IEnumerable<T> origen)
    {
        destino.Clear();
        foreach (var item in origen)
            destino.Add(item);
    }
}
