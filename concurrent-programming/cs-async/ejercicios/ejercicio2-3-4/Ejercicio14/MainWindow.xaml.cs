using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Ejercicio14
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        GestorFicheros gf = new GestorFicheros();

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            string rutaFichero = @".\cachyos-desktop-linux-260809.iso";
            btnLeer.IsEnabled = false;
            label.Content = "Leyendo archivo";

            try
            {
                await Task.Run(() =>
                {
                    gf.LeerArchivo(rutaFichero, callback =>
                    {
                        Dispatcher.Invoke(() =>
                        {
                            progressBar.Value = callback;
                        });
                    });
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al leer el archivo: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally {
                btnLeer.IsEnabled = true;
            }
            
            label.Content = "Archivo leído";
        }
    }
}
