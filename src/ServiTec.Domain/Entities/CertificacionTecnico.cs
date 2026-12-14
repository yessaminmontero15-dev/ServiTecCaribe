using ServiTec.Domain.Exceptions;

namespace ServiTec.Domain.Entities;

public class CertificacionTecnico
{
    protected CertificacionTecnico()
    {
        CodigoCertificacion = string.Empty;
        NombreCertificacion = string.Empty;
    }

    public CertificacionTecnico(
        string codigoCertificacion,
        string nombreCertificacion,
        DateTime fechaEmision,
        DateTime fechaVencimiento)
    {
        if (string.IsNullOrWhiteSpace(codigoCertificacion))
            throw new ReglaNegocioException("El código de certificación es obligatorio.");
        if (string.IsNullOrWhiteSpace(nombreCertificacion))
            throw new ReglaNegocioException("El nombre de la certificación es obligatorio.");
        if (fechaVencimiento.Date <= fechaEmision.Date)
            throw new ReglaNegocioException("La fecha de vencimiento debe ser posterior a la fecha de emisión.");

        CodigoCertificacion = codigoCertificacion.Trim().ToUpperInvariant();
        NombreCertificacion = nombreCertificacion.Trim();
        FechaEmision = fechaEmision.Date;
        FechaVencimiento = fechaVencimiento.Date;
    }

    public int Id { get; private set; }
    public int TecnicoId { get; private set; }
    public string CodigoCertificacion { get; private set; }
    public string NombreCertificacion { get; private set; }
    public DateTime FechaEmision { get; private set; }
    public DateTime FechaVencimiento { get; private set; }

    public bool EstaVigenteEn(DateTime fecha)
        => fecha.Date >= FechaEmision.Date && fecha.Date <= FechaVencimiento.Date;
}
