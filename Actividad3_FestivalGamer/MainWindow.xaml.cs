using System.Windows;
using System.Windows.Input;

namespace Actividad3_FestivalGamer
{
    public partial class MainWindow : Window
    {
        // Información de cada zona. La clave coincide con el Tag de la imagen y del botón.
        private readonly Dictionary<string, string> infoZonas = new Dictionary<string, string>
        {
            { "escenario",   "Escenario principal: finales de los torneos y conciertos." },
            { "foodtruck",   "Food trucks: comida y bebida durante todo el festival." },
            { "tienda",      "Zona de tiendas: merchandising, periféricos y videojuegos." },
            { "vr",          "Zona VR: prueba los últimos dispositivos." },
            { "simuladores", "Simuladores: conducción y vuelo con cabinas reales." },
            { "indie",       "Zona Indie: juega a los juegos de estudios independientes." }
        };

        public MainWindow()
        {
            InitializeComponent();
        }

        // Botón original: información general del festival
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Festival Gamer 2026\n" +
                "Escenario principal, zona de tiendas y food trucks\n" +
                "Además: Realidad Virtual, Simuladores y Zona Indie");
        }

        // Nivel 2: un único evento para todos los botones de zona
        private void Zona_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement elemento)
            {
                MostrarInfoZona(elemento.Tag as string);
            }
        }

        // Nivel 3: al pulsar sobre una imagen del mapa
        private void Zona_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement elemento)
            {
                MostrarInfoZona(elemento.Tag as string);
            }
        }

        // Busca la zona en el diccionario y muestra su información
        private void MostrarInfoZona(string? clave)
        {
            if (clave != null && infoZonas.TryGetValue(clave, out string? texto))
            {
                MessageBox.Show(texto, "Información de la zona",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("No hay información para esta zona.");
            }
        }
    }
}
