using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.Application.Observers;
using ServiTec.Application.Rules;
using ServiTec.Application.Services;
using ServiTec.Domain.Entities;
using ServiTec.Domain.Enums;
using ServiTec.Infrastructure.Notifications;
using ServiTec.Infrastructure.Persistence;
using ServiTec.Infrastructure.Queries;

namespace ServiTec.Tests;

public class PersistenciaYReportesTests : IAsyncLifetime
{
    private readonly string _dbPath;
    private readonly string _connectionString;
    private readonly TestDbContextFactory _contextFactory;

    public PersistenciaYReportesTests()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"servitec_test_{Guid.NewGuid():N}.db");
        _connectionString = $"Data Source={_dbPath}";
        _contextFactory = new TestDbContextFactory(_connectionString);
    }

    public async Task InitializeAsync()
    {
        await DatabaseSeeder.InicializarAsync(_contextFactory);
    }

    public Task DisposeAsync()
    {
        SqliteConnection.ClearAllPools();
        if (File.Exists(_dbPath))
            File.Delete(_dbPath);
        return Task.CompletedTask;
    }

    [Fact]
    public async Task Cuatro_Reportes_LINQ_Ejecutan_En_SQLite_Y_AdoNet_Coincide_Con_EfCore()
    {
        var reporteService = new ReporteService(
            new ReportesEfCoreRepository(_contextFactory),
            new ReporteCostoRepuestosAdoQuery(_connectionString));

        var horas = await reporteService.ObtenerHorasPorTecnicoAsync();
        var fallas = await reporteService.ObtenerEquiposConMasFallasAsync();
        var costosEf = await reporteService.ObtenerCostoRepuestosPorHotelEfCoreAsync();
        var costosAdo = await reporteService.ObtenerCostoRepuestosPorHotelAdoAsync();
        var vencidas = await reporteService.ObtenerOrdenesVencidasAsync(DateTime.Now);

        Assert.NotEmpty(horas);
        Assert.NotEmpty(fallas);
        Assert.NotEmpty(costosEf);
        Assert.NotEmpty(vencidas);

        // Comparación exacta EF Core vs ADO.NET
        Assert.Equal(costosEf.Count, costosAdo.Count);
        for (int i = 0; i < costosEf.Count; i++)
        {
            Assert.Equal(costosEf[i].HotelId, costosAdo[i].HotelId);
            Assert.Equal(costosEf[i].HotelNombre, costosAdo[i].HotelNombre);
            Assert.Equal(costosEf[i].CantidadOrdenesConRepuestos, costosAdo[i].CantidadOrdenesConRepuestos);
            Assert.Equal(costosEf[i].TotalUnidadesUsadas, costosAdo[i].TotalUnidadesUsadas);
            Assert.Equal(costosEf[i].CostoTotalRepuestos, costosAdo[i].CostoTotalRepuestos);
        }
    }

    [Fact]
    public async Task Cerrar_Orden_Descuenta_Inventario_Y_Registra_Notificacion_Al_Hotel()
    {
        var uowFactory = new EfUnitOfWorkFactory(_contextFactory);
        var consultas = new EfConsultasLecturaRepository(_contextFactory);
        var calculadora = new CalculadoraPrioridad(
        [
            new ReglaGarantiaFabricaPrioridad(),
            new ReglaEquipoCriticoInfraestructura(),
            new ReglaCamaraFrigorificaPrioridad(),
            new ReglaHotelPremiumPrioridad(),
            new ReglaPrioridadBase()
        ]);

        IOrdenCerradaObserver[] observers =
        [
            new ActualizadorInventarioObserver(),
            new NotificadorHotelObserver(new EmailHotelNotificador())
        ];

        var service = new OrdenTrabajoService(uowFactory, consultas, calculadora, observers);

        var equipos = await consultas.ListarEquiposPorHotelAsync(null);
        var camara = equipos.First(e => e.RegistraTemperatura);
        var tecnicos = await consultas.ListarTecnicosActivosAsync();
        var repuestos = await consultas.ListarRepuestosAsync();
        var repuesto = repuestos.First();
        var stockInicial = repuesto.StockActual;

        var ordenCreada = await service.CrearOrdenAsync(
            new CrearOrdenTrabajoCommand(camara.Id, TipoMantenimiento.Correctivo, "Prueba integración cierre", DateTime.Today.AddDays(2)));

        await service.AsignarTecnicoAsync(ordenCreada.Id, tecnicos.First().Id);
        await service.IniciarOrdenAsync(ordenCreada.Id);
        await service.CerrarOrdenAsync(new CerrarOrdenCommand(
            ordenCreada.Id,
            3.5m,
            [new ItemRepuestoUsadoCommand(repuesto.Id, 2)],
            -18.2m,
            "Todo normal"));

        var repuestosDespues = await consultas.ListarRepuestosAsync();
        var repuestoActualizado = repuestosDespues.First(r => r.Id == repuesto.Id);
        Assert.Equal(stockInicial - 2, repuestoActualizado.StockActual);

        var notificaciones = await consultas.ListarNotificacionesRecientesAsync();
        Assert.Contains(notificaciones, n => n.CodigoOrden == ordenCreada.CodigoOrden);
    }

    private sealed class TestDbContextFactory : IDbContextFactory<ServiTecDbContext>
    {
        private readonly DbContextOptions<ServiTecDbContext> _options;

        public TestDbContextFactory(string connectionString)
        {
            _options = new DbContextOptionsBuilder<ServiTecDbContext>()
                .UseSqlite(connectionString)
                .Options;
        }

        public ServiTecDbContext CreateDbContext() => new(_options);
    }
}
