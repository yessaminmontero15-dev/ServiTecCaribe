using System.IO;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiTec.Application.Interfaces;
using ServiTec.Application.Observers;
using ServiTec.Application.Rules;
using ServiTec.Application.Services;
using ServiTec.Domain.Interfaces;
using ServiTec.Domain.Repositories;
using ServiTec.Infrastructure.Notifications;
using ServiTec.Infrastructure.Persistence;
using ServiTec.Infrastructure.Queries;
using ServiTec.WPF.Services;
using ServiTec.WPF.ViewModels;

namespace ServiTec.WPF;

/// <summary>
/// Composition Root de la aplicación WPF. Configura la inyección de dependencias y el ciclo de vida.
/// </summary>
public partial class App : System.Windows.Application
{
    private ServiceProvider? _serviceProvider;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var dbPath = Path.Combine(AppContext.BaseDirectory, "servitec_caribe.db");
        var connectionString = $"Data Source={dbPath}";

        var services = new ServiceCollection();
        ConfigurarServicios(services, connectionString);
        _serviceProvider = services.BuildServiceProvider();

        try
        {
            var contextFactory = _serviceProvider.GetRequiredService<IDbContextFactory<ServiTecDbContext>>();
            await DatabaseSeeder.InicializarAsync(contextFactory);

            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            var mainVm = _serviceProvider.GetRequiredService<MainWindowViewModel>();
            mainWindow.DataContext = mainVm;
            mainWindow.Show();

            await mainVm.InicializarAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"No fue posible inicializar la aplicación:\n{ex.Message}",
                "Error de Arranque — ServiTec Caribe",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(-1);
        }
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_serviceProvider is not null)
            await _serviceProvider.DisposeAsync();

        base.OnExit(e);
    }

    private static void ConfigurarServicios(IServiceCollection services, string connectionString)
    {
        // Infraestructura / Persistencia (única capa que conoce EF Core y SQLite)
        services.AddDbContextFactory<ServiTecDbContext>(options => options.UseSqlite(connectionString));
        services.AddSingleton<IUnitOfWorkFactory, EfUnitOfWorkFactory>();
        services.AddSingleton<IConsultasLecturaRepository, EfConsultasLecturaRepository>();
        services.AddSingleton<IReportesQueryRepository, ReportesEfCoreRepository>();
        services.AddSingleton<ICostoRepuestosAdoQuery>(_ => new ReporteCostoRepuestosAdoQuery(connectionString));
        services.AddSingleton<INotificadorHotel, EmailHotelNotificador>();

        // Reglas de prioridad (Strategy + OCP)
        services.AddSingleton<IReglaPrioridad, ReglaGarantiaFabricaPrioridad>();
        services.AddSingleton<IReglaPrioridad, ReglaEquipoCriticoInfraestructura>();
        services.AddSingleton<IReglaPrioridad, ReglaCamaraFrigorificaPrioridad>();
        services.AddSingleton<IReglaPrioridad, ReglaHotelPremiumPrioridad>();
        services.AddSingleton<IReglaPrioridad, ReglaPrioridadBase>();
        services.AddSingleton<ICalculadoraPrioridad, CalculadoraPrioridad>();

        // Observadores al cerrar orden (Observer + OCP)
        services.AddSingleton<IOrdenCerradaObserver, ActualizadorInventarioObserver>();
        services.AddSingleton<IOrdenCerradaObserver, NotificadorHotelObserver>();

        // Servicios de Aplicación
        services.AddTransient<IEquipoService, EquipoService>();
        services.AddTransient<IOrdenTrabajoService, OrdenTrabajoService>();
        services.AddTransient<IReporteService, ReporteService>();

        // Presentación WPF + MVVM
        services.AddSingleton<IDialogService, WpfDialogService>();
        services.AddTransient<OrdenesTrabajoViewModel>();
        services.AddTransient<EquiposViewModel>();
        services.AddTransient<ReportesViewModel>();
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<MainWindow>();
    }
}
