using ServiTec.Application.Rules;
using ServiTec.Domain.Entities;
using ServiTec.Domain.Enums;
using ServiTec.Domain.Interfaces;

namespace ServiTec.Tests;

public class PrioridadRulesTests
{
    private sealed class ReglaCalderaHotelPremiumPrueba : IReglaPrioridad
    {
        public int Precedencia => 10;

        public bool Aplica(Equipo equipo, Hotel hotel, TipoMantenimiento tipoMantenimiento)
            => equipo is Caldera && hotel.Contrato == TipoContrato.Premium;

        public PrioridadOrden CalcularPrioridad(Equipo equipo, Hotel hotel, TipoMantenimiento tipoMantenimiento)
            => PrioridadOrden.Critica;
    }

    [Fact]
    public void Calculadora_Prioridad_Respeta_Reglas_Base_Y_Permite_Extender_Por_OCP()
    {
        var hoy = DateTime.Today;
        var hotelPremium = new Hotel("Hotel Sol", "Punta Cana", "contacto@hotelsol.do", TipoContrato.Premium);
        var caldera = new Caldera(1, "CAL-99", "Bosch", "Cuarto máquinas", hoy.AddMonths(-6), 12m);

        var calculadoraOriginal = new CalculadoraPrioridad(
        [
            new ReglaGarantiaFabricaPrioridad(),
            new ReglaEquipoCriticoInfraestructura(),
            new ReglaCamaraFrigorificaPrioridad(),
            new ReglaHotelPremiumPrioridad(),
            new ReglaPrioridadBase()
        ]);

        // Sin la regla nueva, preventivo en hotel Premium es Media
        Assert.Equal(PrioridadOrden.Media, calculadoraOriginal.Calcular(caldera, hotelPremium, TipoMantenimiento.Preventivo));

        // Agregando nueva regla OCP (Evento de cambio #2) sin modificar CalculadoraPrioridad
        var calculadoraExtendida = new CalculadoraPrioridad(
        [
            new ReglaCalderaHotelPremiumPrueba(),
            new ReglaGarantiaFabricaPrioridad(),
            new ReglaEquipoCriticoInfraestructura(),
            new ReglaCamaraFrigorificaPrioridad(),
            new ReglaHotelPremiumPrioridad(),
            new ReglaPrioridadBase()
        ]);

        Assert.Equal(PrioridadOrden.Critica, calculadoraExtendida.Calcular(caldera, hotelPremium, TipoMantenimiento.Preventivo));
    }
}
