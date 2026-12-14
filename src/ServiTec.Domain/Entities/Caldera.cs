using ServiTec.Domain.Exceptions;
using ServiTec.Domain.Interfaces;

namespace ServiTec.Domain.Entities;

public class Caldera : Equipo, IRequiereCertificacion
{
    public const string CertificacionCalderas = "CERT-CALDERAS";

    protected Caldera()
    {
    }

    public Caldera(
        int hotelId,
        string numeroSerie,
        string marca,
        string ubicacionHotel,
        DateTime fechaInstalacion,
        decimal presionMaximaBar)
        : base(hotelId, numeroSerie, marca, ubicacionHotel, fechaInstalacion)
    {
        if (presionMaximaBar <= 0)
            throw new ReglaNegocioException("La presión máxima en bar debe ser mayor que cero.");

        PresionMaximaBar = presionMaximaBar;
    }

    public decimal PresionMaximaBar { get; private set; }

    public override string TipoEquipoNombre => "Caldera";
    public string CodigoCertificacionRequerida => CertificacionCalderas;
    public override int DiasVentanaAlertaPreventiva => 15;

    public override DateTime CalcularProximoMantenimiento(DateTime fechaReferencia)
        => fechaReferencia.Date.AddMonths(6);

    public override string ObtenerEspecificacionTecnica()
        => $"{base.ObtenerEspecificacionTecnica()} · Máx. {PresionMaximaBar:N1} bar";

    public bool PuedeSerAtendidoPor(Tecnico tecnico, DateTime fechaVisita)
    {
        ArgumentNullException.ThrowIfNull(tecnico);
        return tecnico.Activo && tecnico.TieneCertificacionVigente(CodigoCertificacionRequerida, fechaVisita);
    }
}
