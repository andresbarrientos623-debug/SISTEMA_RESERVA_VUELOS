using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;



namespace SISTEMA_RESERVA_VUELOS
{
    public partial class MainWindow : Window
    {
        string[] nombres = new string[10];
        bool[] reservado = new bool[10];

        public MainWindow()
        {
            InitializeComponent();
            MostrarPuestos();
        }

        
        void MostrarPuestos()
        {
            lstPuestos.Items.Clear();

            int ocupados = 0;
            int disponibles = 0;

            for (int i = 0; i < nombres.Length; i++)
            {
                ListBoxItem item = new ListBoxItem();

                if (reservado[i])
                {
                    item.Content = $"Puesto {i + 1}: Ocupado por {nombres[i]}";
                    item.Background = Brushes.LightCoral;
                    ocupados++;
                }
                else
                {
                    item.Content = $"Puesto {i + 1}: Libre";
                    item.Background = Brushes.LightGreen;
                    disponibles++;
                }

                lstPuestos.Items.Add(item);
            }

            
            txtOcupados.Text = $"Puestos ocupados: {ocupados}";
            txtDisponibles.Text = $"Puestos disponibles: {disponibles}";
        }

        
        private void btnReservar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombre.Text.Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Por favor ingrese su nombre.");
                return;
            }

            for (int i = 0; i < nombres.Length; i++)
            {
                if (!reservado[i])
                {
                    reservado[i] = true;
                    nombres[i] = nombre;
                    MessageBox.Show($"Reserva exitosa. Su asiento es el número {i + 1}");
                    MostrarPuestos();
                    return;
                }
            }

            MessageBox.Show("No hay asientos disponibles.");
        }

        
        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombre.Text.Trim();

            for (int i = 0; i < nombres.Length; i++)
            {
                if (reservado[i] && nombres[i] == nombre)
                {
                    reservado[i] = false;
                    nombres[i] = "";
                    MessageBox.Show($"Reserva cancelada para {nombre} (asiento {i + 1}).");
                    MostrarPuestos();
                    return;
                }
            }

            MessageBox.Show("No se encontró una reserva con ese nombre.");
        }

        
        private void btnMostrar_Click(object sender, RoutedEventArgs e)
        {
            MostrarPuestos();
        }

        
        private void btnReiniciar_Click(object sender, RoutedEventArgs e)
        {
            for (int i = 0; i < nombres.Length; i++)
            {
                nombres[i] = "";
                reservado[i] = false;
            }

            MessageBox.Show("Sistema reiniciado. Todos los puestos están disponibles.");
            MostrarPuestos();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            
        }
    }
}