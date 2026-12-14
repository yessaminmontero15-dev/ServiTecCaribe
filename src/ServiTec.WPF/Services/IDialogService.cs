namespace ServiTec.WPF.Services;

/// <summary>
/// Abstracción para mostrar mensajes al usuario sin acoplar los ViewModels a MessageBox de WPF.
/// </summary>
public interface IDialogService
{
    void MostrarInfo(string titulo, string mensaje);
    void MostrarError(string titulo, string mensaje);
}
