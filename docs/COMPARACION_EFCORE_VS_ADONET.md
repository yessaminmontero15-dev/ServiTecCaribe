# Comparación Técnica: EF Core + LINQ vs. ADO.NET

**Reporte evaluado:** *Costo de repuestos por hotel* (`CostoRepuestosPorHotelDto`)  
**Capas involucradas:** `ServiTec.Infrastructure.Queries.ReportesEfCoreRepository` vs. `ServiTec.Infrastructure.Queries.ReporteCostoRepuestosAdoQuery`

---

## 1. Implementación con EF Core + LINQ

Ubicada en `src/ServiTec.Infrastructure/Queries/ReportesEfCoreRepository.cs`:

```csharp
public async Task<IReadOnlyList<CostoRepuestosPorHotelDto>> ObtenerCostoRepuestosPorHotelEfCoreAsync(
    DateTime? desde,
    DateTime? hasta,
    CancellationToken ct = default)
{
    await using var db = await _contextFactory.CreateDbContextAsync(ct);

    var query = db.OrdenesRepuestos
        .AsNoTracking()
        .Where(r => r.OrdenTrabajo != null && r.OrdenTrabajo.Estado == EstadoOrden.Cerrada);

    if (desde.HasValue)
        query = query.Where(r => r.OrdenTrabajo!.FechaCierre >= desde.Value);
    if (hasta.HasValue)
        query = query.Where(r => r.OrdenTrabajo!.FechaCierre <= hasta.Value);

    var resultados = await query
        .GroupBy(r => new
        {
            r.OrdenTrabajo!.Equipo!.HotelId,
            HotelNombre = r.OrdenTrabajo.Equipo.Hotel!.Nombre,
            Contrato = r.OrdenTrabajo.Equipo.Hotel.Contrato
        })
        .Select(g => new
        {
            g.Key.HotelId,
            g.Key.HotelNombre,
            g.Key.Contrato,
            CantidadOrdenesConRepuestos = g.Select(x => x.OrdenTrabajoId).Distinct().Count(),
            TotalUnidadesUsadas = g.Sum(x => x.Cantidad),
            CostoTotalRepuestos = g.Sum(x => (double)x.Cantidad * (double)x.PrecioUnitarioAplicado)
        })
        .OrderByDescending(x => x.CostoTotalRepuestos)
        .ToListAsync(ct);

    return resultados
        .Select(x => new CostoRepuestosPorHotelDto(
            x.HotelId,
            x.HotelNombre,
            x.Contrato,
            x.CantidadOrdenesConRepuestos,
            x.TotalUnidadesUsadas,
            Convert.ToDecimal(x.CostoTotalRepuestos)))
        .ToList();
}
```

---

## 2. Implementación con ADO.NET puro

Ubicada en `src/ServiTec.Infrastructure/Queries/ReporteCostoRepuestosAdoQuery.cs`:

```csharp
public async Task<IReadOnlyList<CostoRepuestosPorHotelDto>> ObtenerCostoRepuestosPorHotelAdoAsync(
    DateTime? desde,
    DateTime? hasta,
    CancellationToken ct = default)
{
    const string sql = """
        SELECT
            h.Id AS HotelId,
            h.Nombre AS HotelNombre,
            h.Contrato AS Contrato,
            COUNT(DISTINCT ot.Id) AS CantidadOrdenesConRepuestos,
            SUM(orr.Cantidad) AS TotalUnidadesUsadas,
            SUM(orr.Cantidad * orr.PrecioUnitarioAplicado) AS CostoTotalRepuestos
        FROM OrdenesRepuestos orr
        INNER JOIN OrdenesTrabajo ot ON ot.Id = orr.OrdenTrabajoId
        INNER JOIN Equipos eq ON eq.Id = ot.EquipoId
        INNER JOIN Hoteles h ON h.Id = eq.HotelId
        WHERE ot.Estado = @estadoCerrada
          AND (@desde IS NULL OR ot.FechaCierre >= @desde)
          AND (@hasta IS NULL OR ot.FechaCierre <= @hasta)
        GROUP BY h.Id, h.Nombre, h.Contrato
        ORDER BY CostoTotalRepuestos DESC;
        """;

    var resultados = new List<CostoRepuestosPorHotelDto>();

    await using var connection = new SqliteConnection(_connectionString);
    await connection.OpenAsync(ct);

    await using var command = connection.CreateCommand();
    command.CommandText = sql;
    command.Parameters.AddWithValue("@estadoCerrada", (int)EstadoOrden.Cerrada);
    command.Parameters.AddWithValue("@desde", desde.HasValue ? desde.Value : DBNull.Value);
    command.Parameters.AddWithValue("@hasta", hasta.HasValue ? hasta.Value : DBNull.Value);

    await using var reader = await command.ExecuteReaderAsync(ct);
    while (await reader.ReadAsync(ct))
    {
        resultados.Add(new CostoRepuestosPorHotelDto(
            reader.GetInt32(0),
            reader.GetString(1),
            (TipoContrato)reader.GetInt32(2),
            reader.GetInt32(3),
            reader.GetInt32(4),
            Convert.ToDecimal(reader.GetDouble(5))));
    }

    return resultados;
}
```

---

## 3. Comparativa técnica

| Criterio | EF Core + LINQ (`.AsNoTracking()`) | ADO.NET (`SqliteCommand` + `SqliteDataReader`) |
|---|---|---|
| **Seguridad en tiempo de compilación** | Alta: si cambia un nombre de propiedad o relación en `Hotel`, `Equipo` u `OrdenRepuesto`, el compilador falla de inmediato. | Baja: los errores en nombres de tablas/columnas o índices posicionales (`GetInt32(0)`) solo se descubren en tiempo de ejecución. |
| **Portabilidad entre motores (SQLite -> SQL Server)** | Alta: EF Core genera el dialecto SQL correspondiente al proveedor configurado (`UseSqlite` o `UseSqlServer`) sin reescribir la consulta. | Media/Baja: usa `SqliteConnection` y sintaxis SQL específica del motor; al migrar a SQL Server debe reemplazarse por `SqlConnection` y revisar tipos/parámetros. |
| **Rendimiento y memoria** | Muy bueno cuando se usa `.AsNoTracking()` + `.Select(...)` directo a DTO: no instancia entidades ni llena el *Change Tracker*, aunque tiene un pequeño costo inicial de compilación de árbol de expresiones. | Máximo rendimiento posible: lectura directa por *streaming* en `DbDataReader` sin abstracción ni traducción de expresiones LINQ. |
| **Composición dinámica de filtros** | Limpia y segura (`if (desde.HasValue) query = query.Where(...)`) sin generar ramas `OR @param IS NULL` que pueden confundir al optimizador de planes en SQL Server. | Requiere SQL dinámico cuidadoso o predicados `(@param IS NULL OR ...)` que pueden degradar el uso de índices (*parameter sniffing*). |
| **Mantenibilidad** | Alta: homogénea con el resto del proyecto y sin duplicar el esquema en strings SQL. | Menor: obliga a mantener sincronizados los scripts SQL embebidos frente a cada migración del modelo. |

---

## 4. Conclusión argumentada

**Conviene mantener la implementación con EF Core + LINQ (`.AsNoTracking()` + proyección a `CostoRepuestosPorHotelDto`)** como implementación principal en producción. En un reporte agregado por hotel (que devuelve pocas filas y delega `JOIN`, `WHERE`, `GROUP BY`, `COUNT(DISTINCT)` y `SUM` directamente al motor de base de datos), la diferencia de latencia frente a ADO.NET es despreciable, mientras que EF Core protege contra errores silenciosos ante cambios de esquema, permite componer filtros opcionales limpiamente y facilita la migración futura de SQLite a SQL Server prevista por la gerencia.

**¿En qué caso elegiría la otra opción (ADO.NET)?**
1. En consultas de lectura masiva de altísima frecuencia o reportes analíticos complejos (por ejemplo, *CTEs* recursivos, *window functions* como `ROW_NUMBER() OVER (...)`, `PIVOT` o procedimientos almacenados específicos de SQL Server) donde LINQ no logre traducir un SQL óptimo.
2. En procesos *batch* críticos sobre decenas o cientos de miles de registros donde el *overhead* de materialización y traducción de expresiones de EF Core represente un cuello de botella medido en *profiling*, justificando un *micro-ORM* (como Dapper) o `DbDataReader` directo detrás de la misma interfaz `IReportesQueryRepository`.
