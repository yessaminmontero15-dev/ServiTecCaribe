using ServiTec.Domain.Enums;
using ServiTec.Domain.Exceptions;

namespace ServiTec.Domain.Entities;

public class Hotel
{
    private readonly List<Equipo> _equipos = new();

    protected Hotel()
    {
        Nombre = string.Empty;
        Direccion = string.Empty;
        EmailContacto = string.Empty;
    }

    public Hotel(string nombre, string direccion, string emailContacto, TipoContrato contrato)
    {
        Nombre = ValidarTexto(nombre, "El nombre del hotel es obligatorio.");
        Direccion = ValidarTexto(direccion, "La dirección del hotel es obligatoria.");
        EmailContacto = ValidarEmail(emailContacto);
        Contrato = contrato;
    }

    public int Id { get; private set; }
    public string Nombre { get; private set; }
    public string Direccion { get; private set; }
    public string EmailContacto { get; private set; }
    public TipoContrato Contrato { get; private set; }

    public IReadOnlyCollection<Equipo> Equipos => _equipos.AsReadOnly();

    public void ActualizarContrato(TipoContrato nuevoContrato)
    {
        Contrato = nuevoContrato;
    }

    public void ActualizarEmail(string nuevoEmail)
    {
        EmailContacto = ValidarEmail(nuevoEmail);
    }

    private static string ValidarTexto(string valor, string mensajeError)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ReglaNegocioException(mensajeError);
        return valor.Trim();
    }

    private static string ValidarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@') || !email.Contains('.'))
            throw new ReglaNegocioException("El correo de contacto del hotel no tiene un formato válido.");
        return email.Trim();
    }
}
