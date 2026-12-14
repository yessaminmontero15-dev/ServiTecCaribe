using ServiTec.Domain.Enums;
using ServiTec.Domain.Exceptions;
using ServiTec.Domain.Interfaces;

namespace ServiTec.Domain.Entities;

public class OrdenTrabajo
{
    private readonly List<OrdenRepuesto> _repuestosUsados = new();

    protected OrdenTrabajo()
    {
        CodigoOrden = string.Empty;
        Descripcion = string.Empty;
    }

    public OrdenTrabajo(
        string codigoOrden,
        Equipo equipo,
        TipoMantenimiento tipoMantenimiento,
        PrioridadOrden prioridad,
        string descripcion,
        DateTime fechaCreacion,
        DateTime fechaLimite)
    {
        ArgumentNullException.ThrowIfNull(equipo);
        if (string.IsNullOrWhiteSpace(codigoOrden))
            throw new ReglaNegocioException("El código de la orden es obligatorio.");
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new ReglaNegocioException("La descripción del trabajo es obligatoria.");
        if (fechaLimite.Date < fechaCreacion.Date)
            throw new ReglaNegocioException("La fecha límite no puede ser anterior a la fecha de creación.");

        CodigoOrden = codigoOrden.Trim().ToUpperInvariant();
        EquipoId = equipo.Id;
        Equipo = equipo;
        TipoMantenimiento = tipoMantenimiento;
        Prioridad = prioridad;
        Descripcion = descripcion.Trim();
        Estado = EstadoOrden.Abierta;
        FechaCreacion = fechaCreacion;
        FechaLimite = fechaLimite;
    }

    public int Id { get; private set; }
    public string CodigoOrden { get; private set; }
    public int EquipoId { get; private set; }
    public Equipo? Equipo { get; private set; }

    public int? TecnicoId { get; private set; }
    public Tecnico? Tecnico { get; private set; }

    public TipoMantenimiento TipoMantenimiento { get; private set; }
    public EstadoOrden Estado { get; private set; }
    public PrioridadOrden Prioridad { get; private set; }
    public string Descripcion { get; private set; }

    public DateTime FechaCreacion { get; private set; }
    public DateTime FechaLimite { get; private set; }
    public DateTime? FechaAsignacion { get; private set; }
    public DateTime? FechaInicio { get; private set; }
    public DateTime? FechaCierre { get; private set; }

    public decimal HorasTrabajadas { get; private set; }
    public decimal? TemperaturaRegistradaAlCerrar { get; private set; }
    public string? NotasCierre { get; private set; }

    public IReadOnlyCollection<OrdenRepuesto> RepuestosUsados => _repuestosUsados.AsReadOnly();

    public void AsignarTecnico(Tecnico tecnico, DateTime fechaAsignacion)
    {
        ArgumentNullException.ThrowIfNull(tecnico);
        if (Estado != EstadoOrden.Abierta)
            throw new ReglaNegocioException(
                $"Solo se puede asignar un técnico cuando la orden está Abierta (estado actual: {Estado}).");
        if (!tecnico.Activo)
            throw new ReglaNegocioException($"El técnico '{tecnico.NombreCompleto}' no está activo.");
        if (Equipo is null)
            throw new ReglaNegocioException("La orden debe tener el equipo cargado para validar certificaciones.");

        if (Equipo is IRequiereCertificacion equipoCertificado &&
            !equipoCertificado.PuedeSerAtendidoPor(tecnico, fechaAsignacion))
        {
            throw new ReglaNegocioException(
                $"El equipo '{Equipo.TipoEquipoNombre}' exige certificación vigente '{equipoCertificado.CodigoCertificacionRequerida}', la cual '{tecnico.NombreCompleto}' no posee vigente.");
        }

        TecnicoId = tecnico.Id;
        Tecnico = tecnico;
        FechaAsignacion = fechaAsignacion;
        Estado = EstadoOrden.Asignada;
    }

    public void IniciarTrabajo(DateTime fechaInicio)
    {
        if (Estado != EstadoOrden.Asignada)
            throw new ReglaNegocioException(
                $"Solo se puede iniciar una orden en estado Asignada (estado actual: {Estado}).");
        if (TecnicoId is null)
            throw new ReglaNegocioException("No se puede iniciar una orden sin técnico asignado.");

        FechaInicio = fechaInicio;
        Estado = EstadoOrden.EnProceso;
    }

    public void Cerrar(
        decimal horasTrabajadas,
        IEnumerable<(Repuesto Repuesto, int Cantidad)> repuestosUsados,
        decimal? temperaturaRegistrada,
        string? notasCierre,
        DateTime fechaCierre)
    {
        if (Estado != EstadoOrden.EnProceso)
            throw new ReglaNegocioException(
                $"Solo se puede cerrar una orden en estado EnProceso (estado actual: {Estado}).");
        if (horasTrabajadas <= 0)
            throw new ReglaNegocioException("Las horas trabajadas deben ser mayores que cero.");
        if (Equipo is null)
            throw new ReglaNegocioException("La orden debe tener el equipo cargado para validar el cierre.");

        if (Equipo is IRegistraTemperatura equipoConTemperatura)
        {
            if (!temperaturaRegistrada.HasValue)
                throw new ReglaNegocioException(
                    $"El equipo '{Equipo.TipoEquipoNombre}' exige registrar la temperatura en la visita de cierre.");

            equipoConTemperatura.RegistrarTemperaturaVisita(temperaturaRegistrada.Value, fechaCierre);
            TemperaturaRegistradaAlCerrar = temperaturaRegistrada.Value;
        }
        else if (temperaturaRegistrada.HasValue)
        {
            throw new ReglaNegocioException(
                $"El equipo '{Equipo.TipoEquipoNombre}' no admite registro de temperatura.");
        }

        foreach (var (repuesto, cantidad) in repuestosUsados)
        {
            _repuestosUsados.Add(new OrdenRepuesto(Id, repuesto, cantidad));
        }

        HorasTrabajadas = horasTrabajadas;
        NotasCierre = string.IsNullOrWhiteSpace(notasCierre) ? null : notasCierre.Trim();
        FechaCierre = fechaCierre;
        Estado = EstadoOrden.Cerrada;

        Equipo.RegistrarMantenimientoRealizado(fechaCierre);
    }

    public bool EstaVencida(DateTime fechaReferencia)
        => Estado != EstadoOrden.Cerrada && FechaLimite < fechaReferencia;
}
