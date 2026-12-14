using System.Windows;

namespace ServiTec.WPF.Services;

public sealed class WpfDialogService : IDialogService
{
    public void MostrarInfo(string titulo, string mensaje)
        => MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Information);

    public void MostrarError(string titulo, string mensaje)
        => MessageBox.Show(mensaje, titulo, MessageBoxButton.OK, MessageBoxImage.Warning);
}
