# Guía de Autoverificación y Defensa Oral — ServiTec Caribe

Respuestas concretas sobre nuestra implementación para la defensa oral de 10 minutos (páginas 7–8 del enunciado).

---

### 1. ¿Hay algún tipo de equipo en su diseño que herede una operación que no puede realizar?
**No.** En `ServiTec.Domain.Entities`:
- La clase base `Equipo` contiene únicamente lo común a todos los equipos (`NumeroSerie`, `Marca`, `UbicacionHotel`, `FechaInstalacion`, `CalcularProximoMantenimiento`, `ObtenerEspecificacionTecnica`, `DiasVentanaAlertaPreventiva`).
- Trasladarse al taller vive en `ITrasladableAlTaller` (implementada solo por `AireAcondicionado`).
- Registrar temperatura en visita vive en `IRegistraTemperatura` (implementada solo por `CamaraFrigorifica`).
- Exigir certificación vigente vive en `IRequiereCertificacion` (implementada solo por `Ascensor` y `Caldera`).
- Por ejemplo, `PlantaElectrica` no hereda ni implementa ninguna de esas tres operaciones opcionales.

---

### 2. Si se elimina el contrato `Garantía de fábrica`, ¿qué clases desaparecen y cuáles no se tocan?
- **Desaparecen:** únicamente el valor `GarantiaFabrica` del enum `TipoContrato` y la clase de estrategia `ReglaGarantiaFabricaPrioridad` (más su línea de registro en `App.xaml.cs` y el caso en `DatabaseSeeder` si hubiera datos semilla de prueba).
- **No se tocan:** `Hotel`, `Equipo` ni ninguna de sus 5 subclases, `OrdenTrabajo`, `OrdenTrabajoService`, `CalculadoraPrioridad`, ninguna de las otras reglas (`ReglaEquipoCriticoInfraestructura`, `ReglaCamaraFrigorificaPrioridad`, `ReglaHotelPremiumPrioridad`, `ReglaPrioridadBase`), los repositorios ni ninguna vista o ViewModel WPF.

---

### 3. ¿Sus ViewModels crean sus propias dependencias o las reciben? ¿Qué consecuencias tiene cada opción?
**Las reciben por constructor** (`OrdenesTrabajoViewModel`, `EquiposViewModel`, `ReportesViewModel` reciben `IOrdenTrabajoService`, `IEquipoService`, `IReporteService` e `IDialogService` desde el contenedor DI en `App.xaml.cs`).
- **Consecuencia de recibirlas (elegida):** permite pruebas unitarias sin base de datos ni interfaz gráfica (como en `ViewModelsTests`), facilita cambiar implementaciones (SQLite -> SQL Server) sin tocar los ViewModels y cumple DIP.
- **Consecuencia de crearlas dentro (`new`):** acopla la capa de presentación directamente a `ServiTec.Infrastructure` y a EF Core, hace imposible probar el ViewModel aislado y rompe la separación por capas.

---

### 4. ¿Qué ocurriría con los datos en pantalla si dos ventanas compartieran el mismo `DbContext`?
1. **Concurrencia / excepciones en tiempo de ejecución:** `DbContext` no es *thread-safe*; si dos vistas ejecutan operaciones asíncronas (`await CargarDatosAsync()`) al mismo tiempo sobre la misma instancia, EF Core lanza `InvalidOperationException` (*"A second operation was started on this context instance"*).
2. **Datos obsoletos y colisión de seguimiento:** el *Change Tracker* cachearía entidades viejas en memoria; una ventana no vería los cambios guardados por otra, o fallaría al adjuntar/modificar una entidad ya rastreada con la misma clave primaria.
Por eso usamos `IDbContextFactory<ServiTecDbContext>` detrás de `IUnitOfWorkFactory`: cada operación abre y cierra su propio `DbContext` efímero.

---

### 5. ¿Qué diferencia hay, en el SQL generado, entre filtrar antes y después de `ToListAsync()`?
- **Filtrar ANTES de `ToListAsync()`** (sobre `IQueryable<T>`, como en `ReportesEfCoreRepository`): EF Core traduce el `.Where(...)`, `.GroupBy(...)`, `.Sum(...)` y `.OrderBy(...)` a cláusulas `WHERE`, `GROUP BY`, `SUM` y `ORDER BY` en el SQL enviado a SQLite. Con 50 000 órdenes solo viajan por memoria las pocas filas resultantes.
- **Filtrar DESPUÉS de `ToListAsync()`:** EF Core ejecuta un `SELECT * FROM OrdenesTrabajo` sin `WHERE`, carga las 50 000 filas completas en memoria RAM de la aplicación y luego .NET filtra en C# (*client evaluation* innecesaria), multiplicando memoria, latencia y consumo de red cuando se migre a SQL Server.

---

### 6. ¿Qué clase de su solución conoce a la vez la base de datos y la interfaz? Si existe, ¿qué principio viola?
**Ninguna.** Las Vistas (`*.xaml` / `*.xaml.cs`) y los ViewModels (`*ViewModel`) nunca conocen `ServiTecDbContext` ni SQLite/ADO.NET; y los repositorios/consultas en `ServiTec.Infrastructure` nunca conocen controles de WPF ni ViewModels. (Si en un sistema heredado como `GestorOrdenes` existiera una clase así, violaría **SRP** por mezclar UI y persistencia y **DIP** por depender de detalles concretos de ambos extremos).  
*Nota arquitectónica:* `App.xaml.cs` actúa únicamente como **Composition Root** para registrar los pares interfaz-implementación en el arranque, sin contener lógica de negocio, consultas SQL ni controles de UI.

---

### 7. ¿Qué decisión de su diseño sería la más costosa de revertir dentro de un año, y por qué?
1. **Cambiar la estrategia de persistencia o el modelo relacional del dominio (`ServiTecDbContext` + esquema TPH y contratos de `Equipo`/`OrdenTrabajo`)** o, en sentido inverso, si hubiéramos permitido **acceso directo a EF Core desde los ViewModels**: según la Curva de Boehm, revertir decisiones estructurales de fronteras entre capas y esquema de base de datos cuando ya existen 50 000 registros en producción y dos clientes (WPF y app móvil) exige migraciones de datos, refactorización transversal de múltiples módulos y coordinación de todo el equipo. Precisamente por eso aislamos el dominio (`ServiTec.Domain`) y la persistencia (`ServiTec.Infrastructure`) desde el primer día.
