using Microsoft.Data.Sqlite;
using ServiTec.Application.DTOs;
using ServiTec.Application.Interfaces;
using ServiTec.Domain.Enums;

namespace ServiTec.Infrastructure.Queries;

/// <summary>
/// Implementación explícita con ADO.NET puro del reporte de costo de repuestos por hotel
/// para comparación técnica frente a Entity Framework Core + LINQ.
/// </summary>
public sealed class ReporteCostoRepuestosAdoQuery : ICostoRepuestosAdoQuery
{
    private readonly string _connectionString;

    public ReporteCostoRepuestosAdoQuery(string connectionString)
    {
        _connectionString = connectionString;
    }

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
}
