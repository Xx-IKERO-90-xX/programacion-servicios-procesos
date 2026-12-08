using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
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

namespace Ejercicio13
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            label.Content = "Descargando";

            using (WebClient client = new WebClient())
            {
                await client.DownloadFileTaskAsync("https://cdimage.kali.org/kali-2026.3/kali-linux-2026.3-installer-amd64.iso", "./kali-linux-2026.3-installer-amd64.iso");
            }

            label.Content = "Archivo descargado";
        }
    }
}
