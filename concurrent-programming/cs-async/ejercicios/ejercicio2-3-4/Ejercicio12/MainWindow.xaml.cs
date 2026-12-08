using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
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

namespace Ejercicio12
{
    public partial class MainWindow : Window
    {
        private bool ejecutando;
        private List<string> colors = new List<string> {"Green", "Red", "Gray"};
        private int index = 0;



        public MainWindow()
        {
            InitializeComponent();
            ejecutando = true;
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            CambiarFondo();
        }

        public async void CambiarFondo()
        {
            while (ejecutando)
            {
                CambiarColor();
                await Task.Delay(2000);
            }
        }

        public async void CambiarColor()
        {
            switch (colors[index])
            {
                case "Green":
                    label.Background = Brushes.Green;
                    break;
                case "Red":
                    label.Background = Brushes.Red;
                    break;
                case "Gray":
                    label.Background = Brushes.Gray;
                    break;
            }

            index++;
            if (index >= colors.Count)
            {
                index = 0;
            }
        }


        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // Este método se ejecuta cuando cerramos la ventana
            ejecutando = false;
        }
    }
}
