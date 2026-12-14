using Microsoft.EntityFrameworkCore;
using ServiTec.Domain.Entities;
using ServiTec.Domain.Enums;

namespace ServiTec.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task InicializarAsync(
        IDbContextFactory<ServiTecDbContext> contextFactory,
        CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        await db.Database.MigrateAsync(ct);

        if (await db.Hoteles.AnyAsync(ct))
            return;

        var hoy = DateTime.Today;

        var hotelHardRock = new Hotel(
            "Hard Rock Hotel & Casino Punta Cana",
            "Blvd. Turístico del Este Km 28, Macao",
            "mantenimiento@hrhpuntacana.example.com",
            TipoContrato.Premium);

        var hotelBarcelo = new Hotel(
            "Barceló Bávaro Palace",
            "Playa Bávaro Km 1, Punta Cana",
            "ingenieria@barcelobavaro.example.com",
            TipoContrato.GarantiaFabrica);

        var hotelMelia = new Hotel(
            "Meliá Caribe Beach Resort",
            "Playa de Bávaro, Punta Cana",
            "operaciones@meliacaribe.example.com",
            TipoContrato.Basico);

        db.Hoteles.AddRange(hotelHardRock, hotelBarcelo, hotelMelia);
        await db.SaveChangesAsync(ct);

        var equipos = new Equipo[]
        {
            new AireAcondicionado(hotelHardRock.Id, "AC-HR-001", "Carrier", "Lobby Principal", hoy.AddMonths(-8), 60000),
            new Caldera(hotelHardRock.Id, "CAL-HR-002", "Cleaver-Brooks", "Cuarto de Máquinas Norte", hoy.AddMonths(-14), 12.5m),
            new Ascensor(hotelHardRock.Id, "ASC-HR-003", "Otis", "Torre VIP", hoy.AddMonths(-10), 6),
            new CamaraFrigorifica(hotelHardRock.Id, "CAM-HR-004", "Bitzer", "Cocina Central", hoy.AddMonths(-5), -18.0m),

            new PlantaElectrica(hotelBarcelo.Id, "PLT-BB-101", "Caterpillar", "Subestación Sur", hoy.AddMonths(-11), 750m),
            new Ascensor(hotelBarcelo.Id, "ASC-BB-102", "Schindler", "Edificio Convenciones", hoy.AddMonths(-7), 4),
            new AireAcondicionado(hotelBarcelo.Id, "AC-BB-103", "Daikin", "Suite Presidencial", hoy.AddMonths(-4), 36000),

            new CamaraFrigorifica(hotelMelia.Id, "CAM-MC-201", "Copeland", "Restaurante Buffet", hoy.AddMonths(-6), 2.5m),
            new Caldera(hotelMelia.Id, "CAL-MC-202", "Bosch", "Lavandería", hoy.AddMonths(-18), 10.0m)
        };

        db.Equipos.AddRange(equipos);
        await db.SaveChangesAsync(ct);

        var tecCarlos = new Tecnico("Carlos Ramírez", "Ascensores y Calderas", "809-555-0101");
        tecCarlos.AgregarCertificacion(new CertificacionTecnico(
            Ascensor.CertificacionAscensores,
            "Certificación Oficial de Ascensores",
            hoy.AddMonths(-6),
            hoy.AddMonths(18)));
        tecCarlos.AgregarCertificacion(new CertificacionTecnico(
            Caldera.CertificacionCalderas,
            "Certificación de Calderas Industriales",
            hoy.AddMonths(-4),
            hoy.AddMonths(20)));

        var tecElena = new Tecnico("Elena Morales", "Refrigeración y Climatización", "809-555-0102");
        tecElena.AgregarCertificacion(new CertificacionTecnico(
            Caldera.CertificacionCalderas,
            "Certificación de Calderas (Vencida)",
            hoy.AddMonths(-14),
            hoy.AddDays(-10))); // Certificación expirada para demostrar validación de vigencia

        var tecLuis = new Tecnico("Luis Mejía", "Electromecánica y Plantas", "809-555-0103");

        db.Tecnicos.AddRange(tecCarlos, tecElena, tecLuis);

        var repFiltro = new Repuesto("REP-FLT-01", "Filtro HEPA Industrial", 45.00m, 25, 5);
        var repValvula = new Repuesto("REP-VLV-02", "Válvula de Seguridad 15 bar", 185.00m, 12, 3);
        var repSensor = new Repuesto("REP-TMP-03", "Sonda de Temperatura PT100", 95.00m, 18, 4);
        var repContactor = new Repuesto("REP-CNT-04", "Contactor Trifásico 80A", 130.00m, 15, 3);
        var repCorrea = new Repuesto("REP-COR-05", "Correa de Tracción Ascensor", 240.00m, 10, 2);

        db.Repuestos.AddRange(repFiltro, repValvula, repSensor, repContactor, repCorrea);
        await db.SaveChangesAsync(ct);

        // Órdenes de ejemplo cubriendo los 4 estados y los 4 reportes
        var ordenCerrada1 = new OrdenTrabajo(
            "OT-20261201-0001",
            equipos[1], // Caldera Hard Rock
            TipoMantenimiento.Correctivo,
            PrioridadOrden.Alta,
            "Fuga leve en válvula de alivio",
            hoy.AddDays(-12),
            hoy.AddDays(-8));
        ordenCerrada1.AsignarTecnico(tecCarlos, hoy.AddDays(-11));
        ordenCerrada1.IniciarTrabajo(hoy.AddDays(-11));
        ordenCerrada1.Cerrar(4.5m, [(repValvula, 1), (repFiltro, 2)], null, "Válvula reemplazada y presión estabilizada.", hoy.AddDays(-10));

        var ordenCerrada2 = new OrdenTrabajo(
            "OT-20261203-0002",
            equipos[3], // Cámara Frigorífica Hard Rock
            TipoMantenimiento.Correctivo,
            PrioridadOrden.Alta,
            "Variación térmica en compresor secundario",
            hoy.AddDays(-9),
            hoy.AddDays(-5));
        ordenCerrada2.AsignarTecnico(tecElena, hoy.AddDays(-8));
        ordenCerrada2.IniciarTrabajo(hoy.AddDays(-8));
        ordenCerrada2.Cerrar(3.0m, [(repSensor, 2)], -17.8m, "Sonda calibrada y reemplazada.", hoy.AddDays(-7));

        var ordenCerrada3 = new OrdenTrabajo(
            "OT-20261205-0003",
            equipos[4], // Planta Eléctrica Barceló
            TipoMantenimiento.Correctivo,
            PrioridadOrden.Critica,
            "Falla en transferencia automática",
            hoy.AddDays(-7),
            hoy.AddDays(-4));
        ordenCerrada3.AsignarTecnico(tecLuis, hoy.AddDays(-6));
        ordenCerrada3.IniciarTrabajo(hoy.AddDays(-6));
        ordenCerrada3.Cerrar(5.5m, [(repContactor, 2)], null, "Contactor principal sustituido.", hoy.AddDays(-5));

        var ordenVencidaAbierta = new OrdenTrabajo(
            "OT-20261202-0004",
            equipos[7], // Cámara Frigorífica Meliá
            TipoMantenimiento.Correctivo,
            PrioridadOrden.Alta,
            "Alarma de puerta abierta / condensador sucio",
            hoy.AddDays(-10),
            hoy.AddDays(-3)); // Vencida

        var ordenEnProceso = new OrdenTrabajo(
            "OT-20261210-0005",
            equipos[2], // Ascensor Hard Rock
            TipoMantenimiento.Preventivo,
            PrioridadOrden.Alta,
            "Inspección mensual de guías y poleas",
            hoy.AddDays(-4),
            hoy.AddDays(-1)); // Vencida en proceso
        ordenEnProceso.AsignarTecnico(tecCarlos, hoy.AddDays(-3));
        ordenEnProceso.IniciarTrabajo(hoy.AddDays(-2));

        var ordenAsignada = new OrdenTrabajo(
            "OT-20261212-0006",
            equipos[6], // Aire Acondicionado Barceló
            TipoMantenimiento.Preventivo,
            PrioridadOrden.Alta,
            "Limpieza de serpentín y medición de carga",
            hoy.AddDays(-1),
            hoy.AddDays(3));
        ordenAsignada.AsignarTecnico(tecElena, hoy);

        db.OrdenesTrabajo.AddRange(
            ordenCerrada1,
            ordenCerrada2,
            ordenCerrada3,
            ordenVencidaAbierta,
            ordenEnProceso,
            ordenAsignada);

        await db.SaveChangesAsync(ct);

        // Registrar notificaciones históricas de las órdenes cerradas
        db.NotificacionesHoteles.AddRange(
            new NotificacionHotel(hotelHardRock.Id, ordenCerrada1.Id, hotelHardRock.EmailContacto,
                $"Orden {ordenCerrada1.CodigoOrden} cerrada", "Caldera atendida y validada.", hoy.AddDays(-10)),
            new NotificacionHotel(hotelHardRock.Id, ordenCerrada2.Id, hotelHardRock.EmailContacto,
                $"Orden {ordenCerrada2.CodigoOrden} cerrada", "Cámara frigorífica estabilizada en -17.8 °C.", hoy.AddDays(-7)),
            new NotificacionHotel(hotelBarcelo.Id, ordenCerrada3.Id, hotelBarcelo.EmailContacto,
                $"Orden {ordenCerrada3.CodigoOrden} cerrada", "Planta eléctrica con transferencia operativa.", hoy.AddDays(-5)));

        await db.SaveChangesAsync(ct);
    }
}
