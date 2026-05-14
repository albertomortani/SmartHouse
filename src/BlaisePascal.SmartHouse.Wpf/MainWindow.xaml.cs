using BlaisePascal.SmartHouse.Wpf;
using BlaisePascal.SmartHouse.Wpf.Views;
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
using System.Windows.Shapes;

namespace BlaisePascal.SmartHouse.Wpf
{
    /// <summary>
    /// Logica di interazione per MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            MainArea.Content = new LampView();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MainArea.Content = new DoorView();
        }
    }
}
