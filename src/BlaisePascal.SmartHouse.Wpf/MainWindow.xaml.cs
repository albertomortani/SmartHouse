using BlaisePascal.SmartHouse.Application.Devices.Luminuos.Lamps.Commands;
using BlaisePascal.SmartHouse.Application.Devices.Luminuos.Lamps.Queries;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.Infrastructure.Repositories.InMemory.Devices.LuminousDevices;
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

namespace BlaisePascal.SmartHouse.Wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ILampRepository lampRepository;
        public MainWindow()
        {
            InitializeComponent();
            lampRepository = new InMemoryLampRepository();
        }

        private void RefreshLampsList()
        {
            LampsListBox.ItemsSource = new GetAllLampsQuery(lampRepository).Execute();
        }

        private void AddLamp_Click(object sender, RoutedEventArgs e)
        {
            if(nameTextBox.Text != "" && brightnessTextBox.Text != "")
            {
               foreach (char c in brightnessTextBox.Text)
               {
                    if (char.IsDigit(c))
                    {
                        brightnessTextBox.BorderBrush = Brushes.Red;
                    }
               }

                addLampButton.IsEnabled = true;
                new AddLampCommand(lampRepository).Execute(nameTextBox.Text, int.Parse(brightnessTextBox.Text));
                RefreshLampsList();
            }
        }
    }
}