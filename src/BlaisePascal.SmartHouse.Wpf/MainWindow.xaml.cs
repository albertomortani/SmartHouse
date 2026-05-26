using BlaisePascal.SmartHouse.Wpf;
using BlaisePascal.SmartHouse.Wpf.Views;
using Microsoft.Extensions.DependencyInjection;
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
    public partial class MainWindow : Window
    {
        private readonly IServiceProvider _services; 

        public MainWindow(IServiceProvider services)
        {
            InitializeComponent();
            _services = services;
        }

        private void LampButton_Click(object sender, RoutedEventArgs e)
        {
            MainArea.Content = _services.GetRequiredService<LampView>();
        }

        private void DoorButton_Click(object sender, RoutedEventArgs e)
        {
            MainArea.Content = _services.GetRequiredService<DoorView>();
        }

        private void CctvButton_Click(object sender, RoutedEventArgs e)
        {
            //MainArea.Content = _services.GetRequiredService<CCTVView>();
        }

        private void AirConditionerButton_Click(object sender, RoutedEventArgs e)
        {
            //MainArea.Content = _services.GetRequiredService<AirConditionerView>();  
        }

        private void ThermostatButton_Click(object sender, RoutedEventArgs e)
        {
            //MainArea.Content = _services.GetRequiredService<ThermostatView>();
        }
    }
}
