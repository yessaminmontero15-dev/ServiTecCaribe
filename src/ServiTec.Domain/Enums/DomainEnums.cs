namespace ServiTec.Domain.Enums;

public enum TipoContrato
{
    Basico = 1,
    Premium = 2,
    GarantiaFabrica = 3
}

public enum EstadoOrden
{
    Abierta = 1,
    Asignada = 2,
    EnProceso = 3,
    Cerrada = 4
}

public enum PrioridadOrden
{
    Baja = 1,
    Media = 2,
    Alta = 3,
    Critica = 4
}

public enum TipoMantenimiento
{
    Preventivo = 1,
    Correctivo = 2
}

public enum UbicacionOperativaEquipo
{
    EnHotel = 1,
    EnTaller = 2
}
