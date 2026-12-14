using ServiTec.Domain.Entities;
using ServiTec.Domain.Enums;

namespace ServiTec.Domain.Interfaces;

/// <summary>
/// Regla de negocio intercambiable para calcular la prioridad de una orden según equipo y contrato.
/// </summary>
public interface IReglaPrioridad
{
    int Precedencia { get; }
    bool Aplica(Equipo equipo, Hotel hotel, TipoMantenimiento tipoMantenimiento);
    PrioridadOrden CalcularPrioridad(Equipo equipo, Hotel hotel, TipoMantenimiento tipoMantenimiento);
}

/// <summary>
/// Servicio de dominio encargado de evaluar las reglas de prioridad activas.
/// </summary>
public interface ICalculadoraPrioridad
{
    PrioridadOrden Calcular(Equipo equipo, Hotel hotel, TipoMantenimiento tipoMantenimiento);
}
