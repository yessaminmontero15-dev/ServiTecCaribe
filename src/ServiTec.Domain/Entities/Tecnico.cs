using ServiTec.Domain.Exceptions;

namespace ServiTec.Domain.Entities;

public class Tecnico
{
    private readonly List<CertificacionTecnico> _certificaciones = new();

    protected Tecnico()
    {
        NombreCompleto = string.Empty;
        Especialidad = string.Empty;
        Telefono = string.Empty;
    }

    public Tecnico(string nombreCompleto, string especialidad, string telefono, bool activo = true)
    {
        if (string.IsNullOrWhiteSpace(nombreCompleto))
            throw new ReglaNegocioException("El nombre completo del técnico es obligatorio.");
        if (string.IsNullOrWhiteSpace(especialidad))
            throw new ReglaNegocioException("La especialidad del técnico es obligatoria.");
        if (string.IsNullOrWhiteSpace(telefono))
            throw new ReglaNegocioException("El teléfono del técnico es obligatorio.");

        NombreCompleto = nombreCompleto.Trim();
        Especialidad = especialidad.Trim();
        Telefono = telefono.Trim();
        Activo = activo;
    }

    public int Id { get; private set; }
    public string NombreCompleto { get; private set; }
    public string Especialidad { get; private set; }
    public string Telefono { get; private set; }
    public bool Activo { get; private set; }

    public IReadOnlyCollection<CertificacionTecnico> Certificaciones => _certificaciones.AsReadOnly();

    public void AgregarCertificacion(CertificacionTecnico certificacion)
    {
        ArgumentNullException.ThrowIfNull(certificacion);
        _certificaciones.Add(certificacion);
    }

    public bool TieneCertificacionVigente(string codigoCertificacion, DateTime fechaVisita)
    {
        if (string.IsNullOrWhiteSpace(codigoCertificacion))
            return false;

        var codigoNormalizado = codigoCertificacion.Trim().ToUpperInvariant();
        return _certificaciones.Any(c =>
            c.CodigoCertificacion == codigoNormalizado && c.EstaVigenteEn(fechaVisita));
    }

    public void Desactivar() => Activo = false;
    public void Activar() => Activo = true;
}
