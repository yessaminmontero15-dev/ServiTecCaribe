using ServiTec.Domain.Entities;
using ServiTec.Domain.Enums;
using ServiTec.Domain.Interfaces;

namespace ServiTec.Application.Rules;

/// <summary>
/// Evalúa en orden de precedencia las reglas registradas para determinar la prioridad de una orden.
/// </summary>
public sealed class CalculadoraPrioridad : ICalculadoraPrioridad
{
    private readonly IReadOnlyList<IReglaPrioridad> _reglasOrdenadas;

    public CalculadoraPrioridad(IEnumerable<IReglaPrioridad> reglas)
    {
        ArgumentNullException.ThrowIfNull(reglas);
        _reglasOrdenadas = reglas.OrderBy(r => r.Precedencia).ToList();
    }

    public PrioridadOrden Calcular(Equipo equipo, Hotel hotel, TipoMantenimiento tipoMantenimiento)
    {
        ArgumentNullException.ThrowIfNull(equipo);
        ArgumentNullException.ThrowIfNull(hotel);

        foreach (var regla in _reglasOrdenadas)
        {
            if (regla.Aplica(equipo, hotel, tipoMantenimiento))
                return regla.CalcularPrioridad(equipo, hotel, tipoMantenimiento);
        }

        return PrioridadOrden.Media;
    }
}

public sealed class ReglaGarantiaFabricaPrioridad : IReglaPrioridad
{
    public int Precedencia => 20;

    public bool Aplica(Equipo equipo, Hotel hotel, TipoMantenimiento tipoMantenimiento)
        => hotel.Contrato == TipoContrato.GarantiaFabrica;

    public PrioridadOrden CalcularPrioridad(Equipo equipo, Hotel hotel, TipoMantenimiento tipoMantenimiento)
        => tipoMantenimiento == TipoMantenimiento.Correctivo ? PrioridadOrden.Critica : PrioridadOrden.Alta;
}

public sealed class ReglaEquipoCriticoInfraestructura : IReglaPrioridad
{
    public int Precedencia => 30;

    public bool Aplica(Equipo equipo, Hotel hotel, TipoMantenimiento tipoMantenimiento)
        => equipo is Ascensor or PlantaElectrica;

    public PrioridadOrden CalcularPrioridad(Equipo equipo, Hotel hotel, TipoMantenimiento tipoMantenimiento)
        => tipoMantenimiento == TipoMantenimiento.Correctivo ? PrioridadOrden.Critica : PrioridadOrden.Alta;
}

public sealed class ReglaCamaraFrigorificaPrioridad : IReglaPrioridad
{
    public int Precedencia => 40;

    public bool Aplica(Equipo equipo, Hotel hotel, TipoMantenimiento tipoMantenimiento)
        => equipo is CamaraFrigorifica;

    public PrioridadOrden CalcularPrioridad(Equipo equipo, Hotel hotel, TipoMantenimiento tipoMantenimiento)
        => tipoMantenimiento == TipoMantenimiento.Correctivo ? PrioridadOrden.Alta : PrioridadOrden.Media;
}

public sealed class ReglaHotelPremiumPrioridad : IReglaPrioridad
{
    public int Precedencia => 50;

    public bool Aplica(Equipo equipo, Hotel hotel, TipoMantenimiento tipoMantenimiento)
        => hotel.Contrato == TipoContrato.Premium;

    public PrioridadOrden CalcularPrioridad(Equipo equipo, Hotel hotel, TipoMantenimiento tipoMantenimiento)
        => tipoMantenimiento == TipoMantenimiento.Correctivo ? PrioridadOrden.Alta : PrioridadOrden.Media;
}

public sealed class ReglaPrioridadBase : IReglaPrioridad
{
    public int Precedencia => 1000;

    public bool Aplica(Equipo equipo, Hotel hotel, TipoMantenimiento tipoMantenimiento) => true;

    public PrioridadOrden CalcularPrioridad(Equipo equipo, Hotel hotel, TipoMantenimiento tipoMantenimiento)
        => tipoMantenimiento == TipoMantenimiento.Correctivo ? PrioridadOrden.Media : PrioridadOrden.Baja;
}
