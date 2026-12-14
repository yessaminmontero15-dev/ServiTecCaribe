using ServiTec.Domain.Entities;

namespace ServiTec.Domain.Interfaces;

/// <summary>
/// Contrato para equipos cuya intervención exige un técnico con certificación vigente.
/// </summary>
public interface IRequiereCertificacion
{
    string CodigoCertificacionRequerida { get; }
    bool PuedeSerAtendidoPor(Tecnico tecnico, DateTime fechaVisita);
}
