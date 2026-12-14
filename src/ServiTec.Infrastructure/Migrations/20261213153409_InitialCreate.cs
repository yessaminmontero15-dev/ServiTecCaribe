using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiTec.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hoteles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Direccion = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false),
                    EmailContacto = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Contrato = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hoteles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotificacionesHoteles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    HotelId = table.Column<int>(type: "INTEGER", nullable: false),
                    OrdenTrabajoId = table.Column<int>(type: "INTEGER", nullable: false),
                    DestinatarioEmail = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Asunto = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Mensaje = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    FechaEnvio = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificacionesHoteles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Repuestos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Codigo = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    Nombre = table.Column<string>(type: "TEXT", maxLength: 140, nullable: false),
                    PrecioUnitario = table.Column<double>(type: "REAL", nullable: false),
                    StockActual = table.Column<int>(type: "INTEGER", nullable: false),
                    StockMinimo = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Repuestos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tecnicos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NombreCompleto = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    Especialidad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Telefono = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Activo = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tecnicos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Equipos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NumeroSerie = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    Marca = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    UbicacionHotel = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    FechaInstalacion = table.Column<DateTime>(type: "TEXT", nullable: false),
                    FechaUltimoMantenimiento = table.Column<DateTime>(type: "TEXT", nullable: true),
                    HotelId = table.Column<int>(type: "INTEGER", nullable: false),
                    TipoEquipo = table.Column<string>(type: "TEXT", maxLength: 21, nullable: false),
                    CapacidadBtu = table.Column<int>(type: "INTEGER", nullable: true),
                    UbicacionOperativa = table.Column<int>(type: "INTEGER", nullable: true),
                    MotivoTrasladoActual = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    NumeroParadas = table.Column<int>(type: "INTEGER", nullable: true),
                    PresionMaximaBar = table.Column<double>(type: "REAL", nullable: true),
                    TemperaturaObjetivoCelsius = table.Column<double>(type: "REAL", nullable: true),
                    UltimaTemperaturaRegistrada = table.Column<double>(type: "REAL", nullable: true),
                    FechaUltimaLecturaTemperatura = table.Column<DateTime>(type: "TEXT", nullable: true),
                    PotenciaKva = table.Column<double>(type: "REAL", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Equipos_Hoteles_HotelId",
                        column: x => x.HotelId,
                        principalTable: "Hoteles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CertificacionesTecnicos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TecnicoId = table.Column<int>(type: "INTEGER", nullable: false),
                    CodigoCertificacion = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    NombreCertificacion = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    FechaEmision = table.Column<DateTime>(type: "TEXT", nullable: false),
                    FechaVencimiento = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CertificacionesTecnicos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CertificacionesTecnicos_Tecnicos_TecnicoId",
                        column: x => x.TecnicoId,
                        principalTable: "Tecnicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrdenesTrabajo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CodigoOrden = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    EquipoId = table.Column<int>(type: "INTEGER", nullable: false),
                    TecnicoId = table.Column<int>(type: "INTEGER", nullable: true),
                    TipoMantenimiento = table.Column<int>(type: "INTEGER", nullable: false),
                    Estado = table.Column<int>(type: "INTEGER", nullable: false),
                    Prioridad = table.Column<int>(type: "INTEGER", nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "TEXT", nullable: false),
                    FechaLimite = table.Column<DateTime>(type: "TEXT", nullable: false),
                    FechaAsignacion = table.Column<DateTime>(type: "TEXT", nullable: true),
                    FechaInicio = table.Column<DateTime>(type: "TEXT", nullable: true),
                    FechaCierre = table.Column<DateTime>(type: "TEXT", nullable: true),
                    HorasTrabajadas = table.Column<double>(type: "REAL", nullable: false),
                    TemperaturaRegistradaAlCerrar = table.Column<double>(type: "REAL", nullable: true),
                    NotasCierre = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesTrabajo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdenesTrabajo_Equipos_EquipoId",
                        column: x => x.EquipoId,
                        principalTable: "Equipos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesTrabajo_Tecnicos_TecnicoId",
                        column: x => x.TecnicoId,
                        principalTable: "Tecnicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrdenesRepuestos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrdenTrabajoId = table.Column<int>(type: "INTEGER", nullable: false),
                    RepuestoId = table.Column<int>(type: "INTEGER", nullable: false),
                    Cantidad = table.Column<int>(type: "INTEGER", nullable: false),
                    PrecioUnitarioAplicado = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesRepuestos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdenesRepuestos_OrdenesTrabajo_OrdenTrabajoId",
                        column: x => x.OrdenTrabajoId,
                        principalTable: "OrdenesTrabajo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrdenesRepuestos_Repuestos_RepuestoId",
                        column: x => x.RepuestoId,
                        principalTable: "Repuestos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CertificacionesTecnicos_TecnicoId",
                table: "CertificacionesTecnicos",
                column: "TecnicoId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipos_HotelId",
                table: "Equipos",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipos_NumeroSerie",
                table: "Equipos",
                column: "NumeroSerie",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NotificacionesHoteles_FechaEnvio",
                table: "NotificacionesHoteles",
                column: "FechaEnvio");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesRepuestos_OrdenTrabajoId_RepuestoId",
                table: "OrdenesRepuestos",
                columns: new[] { "OrdenTrabajoId", "RepuestoId" });

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesRepuestos_RepuestoId",
                table: "OrdenesRepuestos",
                column: "RepuestoId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesTrabajo_CodigoOrden",
                table: "OrdenesTrabajo",
                column: "CodigoOrden",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesTrabajo_EquipoId",
                table: "OrdenesTrabajo",
                column: "EquipoId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesTrabajo_Estado_FechaCierre_TecnicoId",
                table: "OrdenesTrabajo",
                columns: new[] { "Estado", "FechaCierre", "TecnicoId" });

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesTrabajo_Estado_FechaLimite",
                table: "OrdenesTrabajo",
                columns: new[] { "Estado", "FechaLimite" });

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesTrabajo_TecnicoId",
                table: "OrdenesTrabajo",
                column: "TecnicoId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesTrabajo_TipoMantenimiento_EquipoId",
                table: "OrdenesTrabajo",
                columns: new[] { "TipoMantenimiento", "EquipoId" });

            migrationBuilder.CreateIndex(
                name: "IX_Repuestos_Codigo",
                table: "Repuestos",
                column: "Codigo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CertificacionesTecnicos");

            migrationBuilder.DropTable(
                name: "NotificacionesHoteles");

            migrationBuilder.DropTable(
                name: "OrdenesRepuestos");

            migrationBuilder.DropTable(
                name: "OrdenesTrabajo");

            migrationBuilder.DropTable(
                name: "Repuestos");

            migrationBuilder.DropTable(
                name: "Equipos");

            migrationBuilder.DropTable(
                name: "Tecnicos");

            migrationBuilder.DropTable(
                name: "Hoteles");
        }
    }
}
