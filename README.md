# Práctica Final Integradora INF033 — ServiTec Caribe

Solución completa en **C# / .NET 9**, **WPF**, **`CommunityToolkit.Mvvm` 8.4.2**, **Entity Framework Core + SQLite (con migraciones)**, **LINQ** y **ADO.NET** organizada por capas.

## Estructura de la carpeta `PRACTICA FINAL`

- `ServiTecCaribe.slnx` / `ServiTecCaribe.sln`: Solución de Visual Studio por capas:
  - `src/ServiTec.Domain`: Entidades encapsuladas, validaciones de dominio, interfaces de capacidad (`ITrasladableAlTaller`, `IRegistraTemperatura`, `IRequiereCertificacion`), contratos de reglas y repositorios.
  - `src/ServiTec.Application`: Servicios de aplicación (`EquipoService`, `OrdenTrabajoService`, `ReporteService`), DTOs, comandos, estrategia de prioridades (`CalculadoraPrioridad` + `IReglaPrioridad`) y observadores de cierre (`IOrdenCerradaObserver`).
  - `src/ServiTec.Infrastructure`: Única capa con EF Core y SQLite (`ServiTecDbContext` con herencia TPH, migraciones en `Migrations/`, `EfUnitOfWorkFactory` sobre `IDbContextFactory`, repositorios de lectura `.AsNoTracking()`, los 4 reportes LINQ en `ReportesEfCoreRepository` y la implementación ADO.NET en `ReporteCostoRepuestosAdoQuery`).
  - `src/ServiTec.WPF`: Interfaz de escritorio WPF + MVVM (`OrdenesTrabajoView`, `EquiposView`, `ReportesView`) con código-behind limpio (`InitializeComponent()` únicamente) y Composition Root en `App.xaml.cs`.
  - `tests/ServiTec.Tests`: Pruebas unitarias y de integración con xUnit contra SQLite real migrado.
- `docs/DOCUMENTO_DISENO.md`: Diagrama de capas, diagrama de clases del dominio y respuestas completas de los Bloques A a G.
- `docs/EVENTOS_DE_CAMBIO.md`: Tabla completa de los 6 eventos de cambio sobre las clases concretas de la solución.
- `docs/COMPARACION_EFCORE_VS_ADONET.md`: Comparación de código, rendimiento, portabilidad y conclusión del reporte *Costo de repuestos por hotel*.
- `docs/ADR/`:
  - `ADR-001-Jerarquia-Equipos-Interfaces-Capacidad.md`
  - `ADR-002-Persistencia-TPH-y-DbContextFactory.md`
  - `ADR-003-Strategy-Prioridad-y-Observer-Cierre.md`
- `docs/GUIA_DEFENSA_ORAL.md`: Respuestas a las 7 preguntas de autoverificación para la defensa oral.

## Cómo ejecutar y probar

```powershell
# Compilar y ejecutar pruebas automatizadas
dotnet test

# Ejecutar la aplicación WPF (crea y migra servitec_caribe.db automáticamente al iniciar)
dotnet run --project src/ServiTec.WPF/ServiTec.WPF.csproj
```
