using ServiTec.Domain.Exceptions;

namespace ServiTec.Domain.Entities;

/// <summary>
/// Registro del aviso enviado al hotel al cerrar una orden de trabajo.
/// </summary>
public class NotificacionHotel
{
    protected NotificacionHotel()
    {
        DestinatarioEmail = string.Empty;
        Asunto = string.Empty;
        Mensaje = string.Empty;
    }

    public NotificacionHotel(int hotelId, int ordenTrabajoId, string destinatarioEmail, string asunto, string mensaje, DateTime fechaEnvio)
    {
        if (hotelId <= 0 || ordenTrabajoId <= 0)
            throw new ReglaNegocioException("La notificación debe asociarse a un hotel y orden válidos.");
        if (string.IsNullOrWhiteSpace(destinatarioEmail))
            throw new ReglaNegocioException("El destinatario de correo es obligatorio.");

        HotelId = hotelId;
        OrdenTrabajoId = ordenTrabajoId;
        DestinatarioEmail = destinatarioEmail.Trim();
        Asunto = asunto.Trim();
        Mensaje = mensaje.Trim();
        FechaEnvio = fechaEnvio;
    }

    public int Id { get; private set; }
    public int HotelId { get; private set; }
    public int OrdenTrabajoId { get; private set; }
    public string DestinatarioEmail { get; private set; }
    public string Asunto { get; private set; }
    public string Mensaje { get; private set; }
    public DateTime FechaEnvio { get; private set; }
}
