using System.Windows;
using System.Windows.Media.Imaging;

namespace Actividad1_EstadisticasRedes
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnSeguidores_Click(object sender, RoutedEventArgs e)
        {
            MostrarResultado("Tienes 12.458 seguidores", "seguidores.png");
        }

        private void btnSubs_Click(object sender, RoutedEventArgs e)
        {
            MostrarResultado("Tienes 823 suscriptores", "suscriptores.png");
        }

        // Reto 1: evento del tercer botón
        private void btnIngresos_Click(object sender, RoutedEventArgs e)
        {
            MostrarResultado("Este mes has ingresado 1.250,75 €", "ingresos.png");
        }

        // Reto 2: método común que cambia el texto y la imagen.
        // Así no repetimos el mismo código en cada botón.
        private void MostrarResultado(string texto, string nombreImagen)
        {
            txtResultado.Text = texto;

            // "pack://application:,,,/" apunta a los recursos incluidos en el proyecto
            Uri ruta = new Uri("pack://application:,,,/Images/" + nombreImagen);
            imgResultado.Source = new BitmapImage(ruta);
        }
    }
}
