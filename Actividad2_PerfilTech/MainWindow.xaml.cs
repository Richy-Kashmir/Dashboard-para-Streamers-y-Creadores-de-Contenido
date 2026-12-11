using System.Diagnostics;
using System.Windows;

namespace Actividad2_PerfilTech
{
    public partial class MainWindow : Window
    {
        // Direcciones de ejemplo: cámbialas por las de tu perfil
        private const string UrlGitHub = "https://github.com/Richy-Kashmir";
        private const string UrlLinkedIn = "https://www.linkedin.com/";
        private const string UrlPortfolio = "https://www.portfoliobox.com/es/";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnGitHub_Click(object sender, RoutedEventArgs e)
        {
            AbrirUrl(UrlGitHub);
        }

        private void btnLinkedIn_Click(object sender, RoutedEventArgs e)
        {
            AbrirUrl(UrlLinkedIn);
        }

        private void btnPortfolio_Click(object sender, RoutedEventArgs e)
        {
            AbrirUrl(UrlPortfolio);
        }

        // Reto adicional: abrir una URL en el navegador predeterminado.
        // En .NET (Core/5/6/7/8) hay que poner UseShellExecute = true;
        // si no, Windows intenta ejecutar la URL como si fuera un programa y falla.
        private void AbrirUrl(string url)
        {
            try
            {
                ProcessStartInfo info = new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                };
                Process.Start(info);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido abrir la página:\n" + ex.Message,
                                "Error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }
    }
}
