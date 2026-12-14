using ServiTec.Domain.Entities;
using ServiTec.Domain.Enums;
using ServiTec.Domain.Exceptions;
using ServiTec.Domain.Interfaces;

namespace ServiTec.Tests;

public class DomainModelTests
{
    [Fact]
    public void Equipos_Calculan_Proximo_Mantenimiento_Polimorficamente()
    {
        var baseDate = new DateTime(2026, 1, 15);
        Equipo[] equipos =
        [
            new AireAcondicionado(1, "AC-1", "Carrier", "Lobby", baseDate, 24000),
            new Caldera(1, "CAL-1", "Bosch", "Máquinas", baseDate, 10m),
            new Ascensor(1, "ASC-1", "Otis", "Torre A", baseDate, 5),
            new CamaraFrigorifica(1, "CAM-1", "Bitzer", "Cocina", baseDate, -18m),
            new PlantaElectrica(1, "PLT-1", "CAT", "Subestación", baseDate, 500m)
        ];

        Assert.Equal(baseDate.AddMonths(3), equipos[0].CalcularProximoMantenimiento(baseDate));
        Assert.Equal(baseDate.AddMonths(6), equipos[1].CalcularProximoMantenimiento(baseDate));
        Assert.Equal(baseDate.AddMonths(1), equipos[2].CalcularProximoMantenimiento(baseDate));
        Assert.Equal(baseDate.AddMonths(2), equipos[3].CalcularProximoMantenimiento(baseDate));
        Assert.Equal(baseDate.AddMonths(4), equipos[4].CalcularProximoMantenimiento(baseDate));
    }

    [Fact]
    public void Solo_Equipos_Trasladables_Implementan_ITrasladableAlTaller()
    {
        var hoy = DateTime.Today;
        var ac = new AireAcondicionado(1, "AC-2", "Daikin", "Suite 1", hoy, 18000);
        var ascensor = new Ascensor(1, "ASC-2", "Otis", "Lobby", hoy, 4);
        var planta = new PlantaElectrica(1, "PLT-2", "Cummins", "Patio", hoy, 300m);

        Assert.IsAssignableFrom<ITrasladableAlTaller>(ac);
        Assert.False(ascensor is ITrasladableAlTaller);
        Assert.False(planta is ITrasladableAlTaller);

        ac.TrasladarAlTaller("Revisión de compresor");
        Assert.Equal(UbicacionOperativaEquipo.EnTaller, ac.UbicacionOperativa);
        ac.RetornarAlHotel();
        Assert.Equal(UbicacionOperativaEquipo.EnHotel, ac.UbicacionOperativa);
    }

    [Fact]
    public void Ascensor_Rechaza_Tecnico_Sin_Certificacion_Vigente()
    {
        var hoy = DateTime.Today;
        var ascensor = new Ascensor(1, "ASC-10", "Schindler", "Torre B", hoy.AddMonths(-3), 8);
        var orden = new OrdenTrabajo("OT-001", ascensor, TipoMantenimiento.Preventivo, PrioridadOrden.Alta, "Revisión", hoy, hoy.AddDays(2));

        var tecnicoSinCert = new Tecnico("Pedro Gómez", "General", "809-000-0001");
        Assert.Throws<ReglaNegocioException>(() => orden.AsignarTecnico(tecnicoSinCert, hoy));

        var tecnicoVencido = new Tecnico("Ana Ruiz", "Ascensores", "809-000-0002");
        tecnicoVencido.AgregarCertificacion(new CertificacionTecnico(
            Ascensor.CertificacionAscensores, "Ascensores", hoy.AddYears(-2), hoy.AddDays(-1)));
        Assert.Throws<ReglaNegocioException>(() => orden.AsignarTecnico(tecnicoVencido, hoy));

        var tecnicoVigente = new Tecnico("Carlos Ramírez", "Ascensores", "809-000-0003");
        tecnicoVigente.AgregarCertificacion(new CertificacionTecnico(
            Ascensor.CertificacionAscensores, "Ascensores", hoy.AddMonths(-2), hoy.AddMonths(10)));
        orden.AsignarTecnico(tecnicoVigente, hoy);
        Assert.Equal(EstadoOrden.Asignada, orden.Estado);
    }

    [Fact]
    public void CamaraFrigorifica_Exige_Temperatura_Al_Cerrar_Orden()
    {
        var hoy = DateTime.Today;
        var camara = new CamaraFrigorifica(1, "CAM-10", "Bitzer", "Cocina", hoy.AddMonths(-2), -18m);
        var tecnico = new Tecnico("Elena Morales", "Refrigeración", "809-000-0004");
        var orden = new OrdenTrabajo("OT-002", camara, TipoMantenimiento.Correctivo, PrioridadOrden.Alta, "Falla frío", hoy, hoy.AddDays(1));

        orden.AsignarTecnico(tecnico, hoy);
        orden.IniciarTrabajo(hoy);

        Assert.Throws<ReglaNegocioException>(() =>
            orden.Cerrar(2m, [], null, "Sin lectura", hoy));

        orden.Cerrar(2m, [], -17.5m, "Estabilizada", hoy);
        Assert.Equal(EstadoOrden.Cerrada, orden.Estado);
        Assert.Equal(-17.5m, camara.UltimaTemperaturaRegistrada);
    }

    [Fact]
    public void Equipo_Valida_Invariantes_En_Constructor()
    {
        Assert.Throws<ReglaNegocioException>(() =>
            new PlantaElectrica(1, "", "CAT", "Patio", DateTime.Today, 500m));

        Assert.Throws<ReglaNegocioException>(() =>
            new PlantaElectrica(1, "PLT-X", "CAT", "Patio", DateTime.Today.AddDays(1), 500m));
    }
}
