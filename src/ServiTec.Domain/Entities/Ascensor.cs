using ServiTec.Domain.Exceptions;
using ServiTec.Domain.Interfaces;

namespace ServiTec.Domain.Entities;

public class Ascensor : Equipo, IRequiereCertificacion
{
    public const string CertificacionAscensores = "CERT-ASCENSORES";

    protected Ascensor()
    {
    }

    public Ascensor(
        int hotelId,
        string numeroSerie,
        string marca,
        string ubicacionHotel,
        DateTime fechaInstalacion,
        int numeroParadas)
        : base(hotelId, numeroSerie, marca, ubicacionHotel, fechaInstalacion)
    {
        if (numeroParadas < 2)
            throw new ReglaNegocioException("Un ascensor debe tener al menos 2 paradas.");

        NumeroParadas = numeroParadas;
    }

    public int NumeroParadas { get; private set; }

    public override string TipoEquipoNombre => "Ascensor";
    public string CodigoCertificacionRequerida => CertificacionAscensores;
    public override int DiasVentanaAlertaPreventiva => 5;

    public override DateTime CalcularProximoMantenimiento(DateTime fechaReferencia)
        => fechaReferencia.Date.AddMonths(1);

    public override string ObtenerEspecificacionTecnica()
        => $"{base.ObtenerEspecificacionTecnica()} · {NumeroParadas} paradas";

    public bool PuedeSerAtendidoPor(Tecnico tecnico, DateTime fechaVisita)
    {
        ArgumentNullException.ThrowIfNull(tecnico);
        return tecnico.Activo && tecnico.TieneCertificacionVigente(CodigoCertificacionRequerida, fechaVisita);
    }
}
