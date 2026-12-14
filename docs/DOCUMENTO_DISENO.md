# Documento de Diseño y Arquitectura — ServiTec Caribe (INF033)

**Sistema:** Centro de Coordinación Técnica de Mantenimiento Hotelero (Punta Cana)  
**Stack:** C# / .NET 9 · WPF · `CommunityToolkit.Mvvm` 8.4.2 · Entity Framework Core + SQLite · LINQ · ADO.NET  

---

## 1. Diagrama de Capas de la Solución

```mermaid
flowchart TB
    WPF["ServiTec.WPF (Presentación)<br/>Views XAML (cero lógica en code-behind)<br/>ViewModels (CommunityToolkit.Mvvm 8.4.2)<br/>App.xaml.cs (Composition Root / DI)"]
    APP["ServiTec.Application (Aplicación)<br/>EquipoService · OrdenTrabajoService · ReporteService<br/>DTOs · Commands · CalculadoraPrioridad (Strategy)<br/>Observers de Cierre · Contratos de lectura/reportes"]
    INF["ServiTec.Infrastructure (Persistencia y Adaptadores)<br/>ServiTecDbContext (TPH, Índices, Migraciones SQLite)<br/>EfUnitOfWorkFactory (IDbContextFactory)<br/>ReportesEfCoreRepository · ReporteCostoRepuestosAdoQuery<br/>EmailHotelNotificador · DatabaseSeeder"]
    DOM["ServiTec.Domain (Núcleo del Dominio)<br/>Entidades encapsuladas · Enums · ReglaNegocioException<br/>Interfaces de capacidad (ITrasladableAlTaller, IRegistraTemperatura, IRequiereCertificacion)<br/>Contratos IReglaPrioridad · IUnitOfWorkFactory · Repositorios"]

    WPF -->|"Solo llama a interfaces de Aplicación"| APP
    WPF -.->|"Solo App.xaml.cs registra DI"| INF
    INF -->|"Implementa interfaces de"| APP
    INF -->|"Implementa repositorios de"| DOM
    APP -->|"Depende únicamente de"| DOM
```

**Regla de dependencia:**
- `ServiTec.Domain` no referencia ningún paquete externo ni otra capa.
- `ServiTec.Application` solo referencia `ServiTec.Domain` (cero WPF, cero EF Core, cero SQLite).
- `ServiTec.Infrastructure` es la **única** capa que conoce Entity Framework Core, SQLite y ADO.NET (`Microsoft.Data.Sqlite`).
- `ServiTec.WPF` expone vistas y ViewModels que solo conocen `ServiTec.Application`; únicamente el *Composition Root* (`App.xaml.cs`) ensambla las implementaciones de infraestructura en el contenedor `Microsoft.Extensions.DependencyInjection`.

---

## 2. Diagrama de Clases del Dominio

```mermaid
classDiagram
    class Hotel {
        +int Id
        +string Nombre
        +string Direccion
        +string EmailContacto
        +TipoContrato Contrato
        +ActualizarContrato(TipoContrato)
        +ActualizarEmail(string)
    }

    class Equipo {
        <<abstract>>
        +int Id
        +string NumeroSerie
        +string Marca
        +string UbicacionHotel
        +DateTime FechaInstalacion
        +DateTime? FechaUltimoMantenimiento
        +int HotelId
        +string TipoEquipoNombre*
        +CalcularProximoMantenimiento(DateTime)* DateTime
        +DiasVentanaAlertaPreventiva int
        +ObtenerEspecificacionTecnica() string
        +RegistrarMantenimientoRealizado(DateTime)
    }

    class ITrasladableAlTaller {
        <<interface>>
        +UbicacionOperativaEquipo UbicacionOperativa
        +string? MotivoTrasladoActual
        +TrasladarAlTaller(string)
        +RetornarAlHotel()
    }

    class IRegistraTemperatura {
        <<interface>>
        +decimal TemperaturaObjetivoCelsius
        +decimal? UltimaTemperaturaRegistrada
        +DateTime? FechaUltimaLecturaTemperatura
        +RegistrarTemperaturaVisita(decimal, DateTime)
    }

    class IRequiereCertificacion {
        <<interface>>
        +string CodigoCertificacionRequerida
        +PuedeSerAtendidoPor(Tecnico, DateTime) bool
    }

    class AireAcondicionado {
        +int CapacidadBtu
        +CalcularProximoMantenimiento(DateTime) DateTime
        +TrasladarAlTaller(string)
        +RetornarAlHotel()
    }

    class Caldera {
        +decimal PresionMaximaBar
        +CalcularProximoMantenimiento(DateTime) DateTime
        +PuedeSerAtendidoPor(Tecnico, DateTime) bool
    }

    class Ascensor {
        +int NumeroParadas
        +CalcularProximoMantenimiento(DateTime) DateTime
        +PuedeSerAtendidoPor(Tecnico, DateTime) bool
    }

    class CamaraFrigorifica {
        +decimal TemperaturaObjetivoCelsius
        +CalcularProximoMantenimiento(DateTime) DateTime
        +RegistrarTemperaturaVisita(decimal, DateTime)
    }

    class PlantaElectrica {
        +decimal PotenciaKva
        +CalcularProximoMantenimiento(DateTime) DateTime
    }

    class Tecnico {
        +int Id
        +string NombreCompleto
        +string Especialidad
        +bool Activo
        +TieneCertificacionVigente(string, DateTime) bool
    }

    class CertificacionTecnico {
        +string CodigoCertificacion
        +DateTime FechaEmision
        +DateTime FechaVencimiento
        +EstaVigenteEn(DateTime) bool
    }

    class OrdenTrabajo {
        +string CodigoOrden
        +EstadoOrden Estado
        +PrioridadOrden Prioridad
        +TipoMantenimiento TipoMantenimiento
        +DateTime FechaLimite
        +decimal HorasTrabajadas
        +AsignarTecnico(Tecnico, DateTime)
        +IniciarTrabajo(DateTime)
        +Cerrar(decimal, repuestos, decimal?, string?, DateTime)
    }

    class OrdenRepuesto {
        +int Cantidad
        +decimal PrecioUnitarioAplicado
        +decimal Subtotal
    }

    class Repuesto {
        +string Codigo
        +string Nombre
        +decimal PrecioUnitario
        +int StockActual
        +DescontarStock(int)
    }

    Hotel "1" --> "*" Equipo
    Equipo <|-- AireAcondicionado
    Equipo <|-- Caldera
    Equipo <|-- Ascensor
    Equipo <|-- CamaraFrigorifica
    Equipo <|-- PlantaElectrica
    ITrasladableAlTaller <|.. AireAcondicionado
    IRequiereCertificacion <|.. Caldera
    IRequiereCertificacion <|.. Ascensor
    IRegistraTemperatura <|.. CamaraFrigorifica
    Tecnico "1" --> "*" CertificacionTecnico
    OrdenTrabajo "*" --> "1" Equipo
    OrdenTrabajo "*" --> "0..1" Tecnico
    OrdenTrabajo "1" --> "*" OrdenRepuesto
    OrdenRepuesto "*" --> "1" Repuesto
```

---

## 3. Respuestas Escritas por Bloque

### Bloque A — Modelado del dominio

**Diseño y encapsulación:**  
Todas las entidades (`Hotel`, `Equipo`, `Tecnico`, `CertificacionTecnico`, `Repuesto`, `OrdenTrabajo`, `OrdenRepuesto`, `NotificacionHotel`) exponen propiedades con `private set` y constructores públicos que validan invariantes mediante `ReglaNegocioException` (número de serie obligatorio, fecha de instalación no futura, formato de correo, stock no negativo, fechas de vencimiento válidas y máquina de estados estricta en `OrdenTrabajo`: `Abierta -> Asignada -> EnProceso -> Cerrada`). Se incluyen constructores `protected` sin parámetros exclusivamente para materialización de EF Core.

**Ubicación y justificación de cada comportamiento:**
1. **Mantenimiento preventivo (`Equipo.CalcularProximoMantenimiento(DateTime)`):** ubicado en la clase base `Equipo` como método **abstracto** porque *todos* los equipos reciben mantenimiento preventivo, pero cada subtipo calcula su próxima fecha de forma distinta (`Ascensor` cada 1 mes, `CamaraFrigorifica` cada 2 meses, `AireAcondicionado` cada 3 meses, `PlantaElectrica` cada 4 meses, `Caldera` cada 6 meses).
2. **Traslado al taller (`ITrasladableAlTaller`):** ubicado en una **interfaz** implementada únicamente por `AireAcondicionado` (y por el futuro `DronInspeccion`). Ni `Ascensor`, ni `PlantaElectrica`, ni `Caldera`, ni `CamaraFrigorifica` lo implementan.
3. **Registro de temperatura (`IRegistraTemperatura`):** ubicado en una **interfaz** implementada exclusivamente por `CamaraFrigorifica`. Además, `OrdenTrabajo.Cerrar(...)` verifica `if (Equipo is IRegistraTemperatura)` para exigir la temperatura en la visita de cierre.
4. **Certificación del técnico (`IRequiereCertificacion` + `Tecnico.TieneCertificacionVigente`):** ubicado en una **interfaz** implementada por `Ascensor` (`"CERT-ASCENSORES"`) y `Caldera` (`"CERT-CALDERAS"`), mientras la validación de vigencia vive en `Tecnico` y `CertificacionTecnico`. `OrdenTrabajo.AsignarTecnico(...)` verifica `if (Equipo is IRequiereCertificacion)` antes de aceptar la asignación.

**Preguntas del Bloque A:**
- **¿Qué comportamiento es común a todos los equipos y cuál no?**  
  Es común a todos: identidad, número de serie, marca, ubicación en el hotel, fecha de instalación, registro de último mantenimiento, la ventana de alerta preventiva (`DiasVentanaAlertaPreventiva`), el resumen técnico y la obligación de calcular su próximo mantenimiento preventivo (`CalcularProximoMantenimiento`). No es común: trasladarse al taller (`ITrasladableAlTaller`), exigir certificación vigente del técnico (`IRequiereCertificacion`) ni registrar temperatura en cada visita (`IRegistraTemperatura`).
- **¿Qué ocurriría en su diseño si un tipo de equipo no pudiera cumplir una operación de su clase base?**  
  Se rompería el **Principio de Sustitución de Liskov (LSP)**: cualquier cliente que trabaje contra `Equipo` recibiría una `NotSupportedException` inesperada (como llamar `TrasladarAlTaller()` sobre un `Ascensor`) o un comportamiento silencioso incorrecto, obligando al código llamador a conocer tipos concretos (`if (equipo is not Ascensor)`) y destruyendo el polimorfismo.
- **¿Por qué eligió un método abstracto, virtual o una interfaz en cada caso?**  
  - **Abstracto (`CalcularProximoMantenimiento`, `TipoEquipoNombre`):** todos los equipos tienen la obligación de proveerlo y no existe una fórmula por defecto válida; el compilador garantiza que ningún subtipo nuevo olvide implementarlo.  
  - **Virtual (`ObtenerEspecificacionTecnica`, `DiasVentanaAlertaPreventiva`):** existe un comportamiento base válido y seguro para todos los equipos que las subclases pueden enriquecer o ajustar sin romper el contrato base.  
  - **Interfaz (`ITrasladableAlTaller`, `IRegistraTemperatura`, `IRequiereCertificacion`):** modela capacidades ortogonales que solo posee un subconjunto de equipos; evita contaminar la clase base (ISP) y permite comprobar capacidades de forma segura mediante *pattern matching*.

---

### Bloque B — Principios SOLID

| Principio | Ejemplo concreto en esta solución | Cambio futuro del negocio que protege (1 línea) |
|---|---|---|
| **S — SRP** | `OrdenTrabajo` gestiona su estado e invariantes, `CalculadoraPrioridad` calcula prioridades, `ActualizadorInventarioObserver` descuenta stock y `NotificadorHotelObserver` avisa al hotel. | Protege que cambiar la plantilla de correo o la lógica de stock no obligue a tocar el ciclo de vida de `OrdenTrabajo`. |
| **O — OCP** | `CalculadoraPrioridad` recibe `IEnumerable<IReglaPrioridad>` y `OrdenTrabajoService` recibe `IEnumerable<IOrdenCerradaObserver>`. | Protege la adición de nuevas reglas de prioridad o nuevas acciones al cerrar una orden (como auditoría) sin modificar código existente. |
| **L — LSP** | Ninguna subclase de `Equipo` hereda `TrasladarAlTaller` ni `RegistrarTemperaturaVisita`; cualquier subtipo sustituye a `Equipo` de forma segura en `OrdenTrabajo` y `EquipoService`. | Protege la incorporación de nuevos equipos (como un dron sin certificación o un transformador fijo) sin provocar excepciones en tiempo de ejecución. |
| **I — ISP** | `ITrasladableAlTaller`, `IRegistraTemperatura` e `IRequiereCertificacion` están separadas en contratos mínimos por capacidad. | Protege que agregar una nueva capacidad específica (p. ej. `IRequiereCalibracion`) no afecte ni obligue a recompilar los demás tipos de equipos. |
| **D — DIP** | `OrdenTrabajoService`, `EquipoService` y `Reportes` dependen de `IUnitOfWorkFactory`, `IConsultasLecturaRepository`, `ICalculadoraPrioridad` e `INotificadorHotel`; los ViewModels dependen solo de interfaces de `Application` e `IDialogService`. | Protege la migración de SQLite a SQL Server y la reutilización de toda la lógica de negocio en la futura aplicación móvil. |

**Preguntas del Bloque B:**
- **¿Qué clase modificaría para añadir la regla «hoteles Premium con calderas tienen prioridad crítica»?**  
  No se modifica ninguna clase del dominio ni de servicios (`OrdenTrabajo`, `CalculadoraPrioridad`, `OrdenTrabajoService`). Se **crea** una nueva clase `ReglaCalderaHotelPremium : IReglaPrioridad` (con `Precedencia = 10`, menor a la de reglas generales) y únicamente se añade su línea de registro en el *Composition Root* (`ServiTec.WPF/App.xaml.cs`, dentro de `ConfigurarServicios`).
- **¿Quién crea las dependencias de sus ViewModels?**  
  El contenedor de inyección de dependencias (`ServiceProvider` de `Microsoft.Extensions.DependencyInjection`) configurado en el *Composition Root* (`App.xaml.cs`). Los ViewModels reciben sus servicios por constructor y jamás hacen `new OrdenTrabajoService(...)` ni `new ServiTecDbContext(...)`.

---

### Bloque C — Patrones de diseño

| Tensión del escenario | Patrón aplicado | Problema concreto que resuelve | Complejidad que introduce |
|---|---|---|---|
| **1. Acceso a datos e independencia de SQLite -> SQL Server + concurrencia en WPF** | **Repository + Unit of Work (`IUnitOfWorkFactory` / `EfUnitOfWorkFactory` sobre `IDbContextFactory`)** | Aísla EF Core en `ServiTec.Infrastructure`, permite transacciones atómicas entre `OrdenTrabajo` y `Repuesto` al cerrar una orden, y garantiza un `DbContext` corto por operación. | Requiere definir interfaces de repositorio/UoW y clases adaptadoras en infraestructura en lugar de inyectar `DbContext` directo. |
| **2. Reglas de prioridad cambiantes según equipo y contrato sin "tocar todo"** | **Strategy (`ICalculadoraPrioridad` + `IReglaPrioridad`)** | Elimina condicionales gigantes (`switch`) y encapsula cada criterio de prioridad en una estrategia independiente ordenada por `Precedencia`. | Aumenta la cantidad de clases pequeñas y exige mantener clara la precedencia cuando dos reglas coinciden. |
| **3. Múltiples efectos secundarios al cerrar una orden (avisar hotel, inventario, futura auditoría)** | **Observer (`IOrdenCerradaObserver`)** | Desacopla `OrdenTrabajoService.CerrarOrdenAsync` de los consumidores del evento de cierre (`ActualizadorInventarioObserver`, `NotificadorHotelObserver`). | Obliga a coordinar el orden de ejecución (`OrdenEjecucion`) y asegurar que todos compartan el mismo `IUnitOfWork` si modifican datos. |
| **4. Interfaz WPF reactiva sin lógica en code-behind y con futura app móvil** | **MVVM (`CommunityToolkit.Mvvm` 8.4.2) + Inyección de Dependencias** | Sincroniza estado y acciones vía *Data Binding* (`INotifyPropertyChanged`, `[RelayCommand]`) dejando las Views libres de lógica y los ViewModels probables sin UI. | Requiere DTOs/propiedades observables y abstracciones como `IDialogService` para diálogos de usuario. |

---

### Bloque D — Persistencia con EF Core, SQLite y ADO.NET

**`ServiTecDbContext` y relaciones:**  
- `Hotel` 1 — * `Equipo` (`DeleteBehavior.Restrict`)
- `Equipo` 1 — * `OrdenTrabajo` (`DeleteBehavior.Restrict`)
- `Tecnico` 1 — * `CertificacionTecnico` (`DeleteBehavior.Cascade`)
- `Tecnico` 0..1 — * `OrdenTrabajo` (`DeleteBehavior.Restrict`)
- `OrdenTrabajo` 1 — * `OrdenRepuesto` (`DeleteBehavior.Cascade`) y `Repuesto` 1 — * `OrdenRepuesto` (`DeleteBehavior.Restrict`)
- `NotificacionHotel` almacena los avisos emitidos al cerrar órdenes.
- **Estrategia de herencia:** **TPH (*Table Per Hierarchy*)** sobre la tabla `Equipos` con columna discriminadora `string` llamada `TipoEquipo` (`AireAcondicionado`, `Caldera`, `Ascensor`, `CamaraFrigorifica`, `PlantaElectrica`). Se eligió TPH frente a TPT porque todas las consultas principales (listado por hotel, órdenes de trabajo y reportes) consultan equipos heterogéneos en una sola consulta sin requerir 5 `LEFT JOIN` por fila, lo cual es crítico al escalar a 50 000 órdenes.
- **Migraciones:** Generadas con `dotnet ef migrations add InitialCreate` en `src/ServiTec.Infrastructure/Migrations` y aplicadas automáticamente al arrancar mediante `await db.Database.MigrateAsync()`.
- **Comparación EF Core vs. ADO.NET:** Documentada con código completo y conclusión en [COMPARACION_EFCORE_VS_ADONET.md](./COMPARACION_EFCORE_VS_ADONET.md).

**Preguntas del Bloque D:**
- **¿Cuánto vive su `DbContext` y por qué?**  
  Vive únicamente lo que dura una operación de negocio o consulta (milisegundos), creado por `IDbContextFactory<ServiTecDbContext>` mediante `await using var db = await _contextFactory.CreateDbContextAsync(ct)` dentro de `EfUnitOfWorkFactory` y los repositorios de lectura. Nunca es Singleton ni vive toda la vida de una ventana WPF porque `DbContext` no es *thread-safe* y su *Change Tracker* acumularía entidades obsoletas provocando datos desactualizados o conflictos de seguimiento entre vistas.
- **¿Qué consultas son de solo lectura y cómo lo refleja en el código?**  
  Todos los listados (`EfConsultasLecturaRepository`) y los 4 reportes (`ReportesEfCoreRepository`) son de solo lectura. Se refleja explícitamente en el código llamando a `.AsNoTracking()` en cada consulta y proyectando directamente a DTOs (`Select(x => new ...Dto(...))`), evitando sobrecarga de memoria y seguimiento en el *Change Tracker*.
- **¿Qué capa es la única que conoce EF Core?**  
  Exclusivamente **`ServiTec.Infrastructure`**. Ni `ServiTec.Domain`, ni `ServiTec.Application`, ni las Vistas o ViewModels de `ServiTec.WPF` importan `Microsoft.EntityFrameworkCore`.

---

### Bloque E — Reportes con LINQ

Los cuatro reportes viven en `ReportesEfCoreRepository` (`src/ServiTec.Infrastructure/Queries/ReportesEfCoreRepository.cs`):

1. **Horas por técnico (`ObtenerHorasPorTecnicoAsync`):**
   - **En BD (SQL):** `WHERE Estado = Cerrada AND TecnicoId IS NOT NULL` (más rango de `FechaCierre`), `INNER JOIN Tecnicos`, `GROUP BY TecnicoId, NombreCompleto, Especialidad`, `COUNT(*)`, `SUM(HorasTrabajadas)` y `ORDER BY TotalHoras DESC`.
   - **En memoria:** nada (materialización directa de la lista pequeña de técnicos).
   - **Con 50 000 órdenes:** utiliza el índice compuesto `(Estado, FechaCierre, TecnicoId)` y devuelve únicamente ~N filas (una por técnico activo), manteniendo tiempos en pocos milisegundos.
2. **Equipos con más fallas (`ObtenerEquiposConMasFallasAsync`):**
   - **En BD (SQL):** `WHERE TipoMantenimiento = Correctivo`, `INNER JOIN Equipos` + `Hoteles`, `GROUP BY EquipoId, NumeroSerie, TipoEquipo, HotelNombre`, `COUNT(*)`, `ORDER BY TotalFallas DESC`, `LIMIT @top`.
   - **En memoria:** únicamente la traducción de etiqueta legible del discriminador (`FormatearTipoEquipo`) sobre las 20 filas finales del *Top N*.
   - **Con 50 000 órdenes:** usa el índice `(TipoMantenimiento, EquipoId)` y solo transfiere `top` filas (20 por defecto) a la aplicación.
3. **Costo de repuestos por hotel (`ObtenerCostoRepuestosPorHotelEfCoreAsync`):**
   - **En BD (SQL):** `WHERE OrdenTrabajo.Estado = Cerrada` (más filtro de fechas), `JOIN` a `OrdenesTrabajo -> Equipos -> Hoteles`, `GROUP BY HotelId, HotelNombre, Contrato`, `COUNT(DISTINCT OrdenTrabajoId)`, `SUM(Cantidad)` y `SUM(Cantidad * PrecioUnitarioAplicado)`, `ORDER BY CostoTotalRepuestos DESC`.
   - **En memoria:** nada; devuelve solo una fila por hotel.
   - **Con 50 000 órdenes:** muy eficiente porque toda la multiplicación y agregación ocurre en el motor SQL; requiere mantener índices en claves foráneas (`OrdenTrabajoId`, `EquipoId`, `HotelId`).
4. **Órdenes vencidas (`ObtenerOrdenesVencidasAsync`):**
   - **En BD (SQL):** `WHERE Estado <> Cerrada AND FechaLimite < @fechaReferencia`, `ORDER BY FechaLimite`, `SELECT` proyectado solo con las 9 columnas necesarias y `.AsNoTracking()`.
   - **En memoria:** únicamente el cálculo de `DiasAtraso = (fechaReferencia.Date - FechaLimite.Date).TotalDays` sobre las filas ya filtradas.
   - **Con 50 000 órdenes:** el filtro por índice `(Estado, FechaLimite)` descarta al instante todas las órdenes cerradas históricas (que serán la inmensa mayoría de las 50 000); si el backlog abierto creciera a miles de registros sin cerrar, bastaría agregar paginación (`Take`/`Skip`) sin cambiar la lógica.

---

### Bloque F — Presentación con WPF y MVVM

Se implementaron tres vistas completas en `ServiTec.WPF/Views`:
- `OrdenesTrabajoView` + `OrdenesTrabajoViewModel` (filtros, creación con prioridad automática, flujo completo `Abierta -> Asignada -> EnProceso -> Cerrada`, validación de certificación, temperatura obligatoria en cámaras frigoríficas, repuestos usados y avisos a hoteles).
- `EquiposView` + `EquiposViewModel` (filtro por hotel, registro de los 5 tipos de equipo, cálculo polimórfico del próximo preventivo y traslado al taller habilitado solo para `ITrasladableAlTaller`).
- `ReportesView` + `ReportesViewModel` (los 4 reportes de fin de mes + comparativa en vivo EF Core vs. ADO.NET).

Todas usan `CommunityToolkit.Mvvm` **8.4.2** con clases `partial`, herencia de `ObservableObject`, atributos `[ObservableProperty]` y `[RelayCommand]` asíncronos (`Task`) con indicador `EstaCargando` para nunca congelar el hilo de UI. Todos los archivos `*.xaml.cs` contienen únicamente `InitializeComponent();`.

**Preguntas del Bloque F:**
- **¿Qué partes de su solución podría reutilizar la futura aplicación móvil sin cambios?**  
  El **100 % de `ServiTec.Domain` y `ServiTec.Application`** (ambos proyectos en `net9.0` puro sin referencias a WPF ni a EF Core): entidades, validaciones, reglas `IReglaPrioridad`, observadores `IOrdenCerradaObserver`, DTOs, comandos y servicios `EquipoService`, `OrdenTrabajoService` y `ReporteService`. Si la app móvil sincroniza SQLite local también reutiliza `ServiTec.Infrastructure`; si consume un backend central, los mismos servicios se exponen detrás de un API REST.
- **¿Por qué el ViewModel no debe conocer controles de WPF?**  
  Porque acoplaría el ViewModel al hilo STA y a ensamblados exclusivos de Windows (`System.Windows.Controls`, `MessageBox`), impidiendo probarlo en pruebas unitarias automatizadas (como demostramos en `ViewModelsTests`), violando el Principio de Inversión de Dependencias y bloqueando su reutilización en .NET MAUI o web.

---

### Bloque G — Refactoring de `GestorOrdenes`

**1. Code smells identificados y principio SOLID violado:**

| Code smell en `GestorOrdenes` | Principio SOLID violado | Consecuencia |
|---|---|---|
| **God Class / Large Class** (abre BD, ejecuta SQL, calcula prioridad, envía correo, descuenta inventario y muestra `MessageBox`) | **SRP** | Cualquier cambio (plantilla de correo, SQL, UI o prioridad) obliga a editar y revalidar la misma clase monolítica. |
| **Switch Statement de 200 líneas** por tipo de equipo y contrato | **OCP** | Añadir un equipo o regla de prioridad exige modificar el `switch` central con alto riesgo de regresión. |
| **Tight Coupling a infraestructura y UI** (`SqlConnection` y `MessageBox.Show` directos) | **DIP** | Imposible probar sin base de datos real ni interfaz gráfica; bloquea migración a móvil o SQL Server. |
| **Long Method** mezclando flujo de negocio, SQL y formato de pantalla | **SRP / Cohesión** | Dificulta la lectura, duplicación de validaciones y pruebas aisladas. |
| **Primitive Obsession / Type Code** (tipos de equipo y estados tratados como strings/ints sueltos en el `switch`) | **OCP / LSP** | Reglas como traslado o certificación se dispersan en `if` repetidos por todo el código. |

**2. Secuencia ordenada de refactorizaciones (sin reescritura total):**
1. **Escribir pruebas de caracterización (*Characterization Tests*):** capturar el comportamiento actual observable de `GestorOrdenes` (prioridades resultantes, stock descontado, errores esperados) como red de seguridad antes de mover una línea.
2. **Extract Interface / Separate UI (`IDialogService`):** extraer el `MessageBox.Show(...)` detrás de una interfaz inyectada (implementada por `WpfDialogService` en producción y un doble falso en tests). *Esto destraba las pruebas automáticas sin ventanas.*
3. **Extract Class (Capa de Datos):** extraer el SQL escrito a mano a una clase repositorio concreta detrás de `IOrdenTrabajoRepository` / `IUnitOfWork`, sin cambiar aún la lógica del negocio ni el motor SQL.
4. **Replace Conditional with Polymorphism / Strategy:** extraer el `switch` de 200 líneas a `ICalculadoraPrioridad` y clases `IReglaPrioridad` una rama a la vez, verificando en cada paso que las pruebas de caracterización sigan devolviendo exactamente la misma prioridad.
5. **Extract Class + Introduce Observer:** mover el envío de correo (`INotificadorHotel` -> `NotificadorHotelObserver`) y el descuento de inventario (`ActualizadorInventarioObserver`) fuera del método principal de cierre hacia `IOrdenCerradaObserver`.
6. **Move Method / Encapsulate Domain State:** trasladar las transiciones de estado y validaciones desde los métodos procedimentales hacia `OrdenTrabajo` y la jerarquía `Equipo`.

**Preguntas del Bloque G:**
- **¿Por qué empezaría por el paso que eligió?**  
  Porque sin pruebas de caracterización ni aislar el `MessageBox` de la UI, cualquier refactorización posterior sería "a ciegas": no se podría ejecutar una suite automatizada rápida para confirmar que no se rompió ninguna regla de negocio heredada.
- **¿Cómo comprobaría que cada paso conserva el comportamiento original?**  
  Ejecutando la suite de pruebas de caracterización (*Golden Master* sobre entradas representativas de cada combinación de equipo, contrato, stock y estado) después de **cada** paso atómico de refactorización; si todas pasan en verde tras cada extracción, se garantiza preservación funcional continua sin detener la operación del sistema.
