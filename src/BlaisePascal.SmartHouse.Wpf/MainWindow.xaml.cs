using BlaisePascal.SmartHouse.Application.Devices.Luminuos.Lamps.Commands;
using BlaisePascal.SmartHouse.Application.Devices.Luminuos.Lamps.Queries;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.Lamps.Commands;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.Lamps.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.LuminuosDevices;
using BlaisePascal.SmartHouse.Infrastructure.Repositories.InMemory.Devices.LuminousDevices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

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
            RefreshLampsList();
        }

        private LampDto? SelectedLamp => lampsList.SelectedItem as LampDto;

        private void ShowControls()
        {
            brightenButton.IsEnabled = true;
            dimmerButton.IsEnabled = true;
            setBrightnessButton.IsEnabled = true;
            setNewBrightnessTextBox.IsReadOnly = false;
            removeLampButton.IsEnabled = true;
        }

        private void HideControls()
        {
            brightenButton.IsEnabled = false;
            dimmerButton.IsEnabled = false;
            setBrightnessButton.IsEnabled = false;
            setNewBrightnessTextBox.IsReadOnly = true;
            removeLampButton.IsEnabled = false;
        }

        
        private void inputNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(inputNameTextBox.Text))
            {
                addLampButton.IsEnabled = true;
            }

            else
                addLampButton.IsEnabled = false;
        }

        private void inputBrightnessTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
        private void inputNameTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            lampsList.SelectedItem = null;
        }

        private void inputBrightnessTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            lampsList.SelectedItem = null;
        }

        private void addLampButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                lampsList.SelectedItem = null;

                if (string.IsNullOrEmpty(inputBrightnessTextBox.Text))
                {
                    new AddLampCommand(lampRepository).Execute(inputNameTextBox.Text);
                    
                } else
                {
                    int brightness = int.Parse(inputBrightnessTextBox.Text);
                    new AddLampCommand(lampRepository).Execute(inputNameTextBox.Text, brightness);
                }

                inputNameTextBox.Text = "";
                inputBrightnessTextBox.Text = "";
                addLampButton.IsEnabled = false;
                RefreshLampsList();
            } 

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                inputBrightnessTextBox.Clear();
                inputBrightnessTextBox.Focus();
            }
        }

        private void RefreshLampsList()
        {
            lampsList.ItemsSource = new GetAllLampsQuery(lampRepository).Execute();
        }

        private void lampsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(SelectedLamp != null)
                ShowControls();

            else 
                HideControls();
        }

        private void setNewBrightnessTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!(string.IsNullOrWhiteSpace(setNewBrightnessTextBox.Text)))
            {
                setBrightnessButton.IsEnabled = true;
            }
        }

        private void setNewBrightnessTextBox_GotFocus(object sender, RoutedEventArgs e)
        {

        }

        private void setBrightnessButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var newBrightness = int.Parse(setNewBrightnessTextBox.Text);
                new SetBrightnessLampCommand(lampRepository).Execute(SelectedLamp.Id, newBrightness);
                setNewBrightnessTextBox.Text = "";
                RefreshLampsList();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                setNewBrightnessTextBox.Clear();
                setNewBrightnessTextBox.Focus();
            }
        }

        private void brightenButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var newBrightness = int.Parse(setNewBrightnessTextBox.Text);
                new BrightenLampCommand(lampRepository).Execute(SelectedLamp.Id, newBrightness);
                setNewBrightnessTextBox.Text = "";
                RefreshLampsList();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                setNewBrightnessTextBox.Clear();
                setNewBrightnessTextBox.Focus();
            }
        }

        private void dimmerButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var newBrightness = int.Parse(setNewBrightnessTextBox.Text);
                new DimmerLampCommand(lampRepository).Execute(SelectedLamp.Id, newBrightness);
                setNewBrightnessTextBox.Text = "";
                RefreshLampsList();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                setNewBrightnessTextBox.Clear();
                setNewBrightnessTextBox.Focus();
            }
        }


        private void ToggleButtonClick(object sender, RoutedEventArgs e)
        {
            var pressedButton = sender as Button;

            if (pressedButton != null)
            {
                // 2. Prendiamo la lampada della card (il DataContext)
                // Usa "LampDto" se necessario
                var LampfromButton = pressedButton.DataContext as LampDto;

                if (LampfromButton != null)
                {
                    // 3. Controlliamo il DATO (non la grafica!)
                    if (LampfromButton.DeviceStatus == "Off")
                    {
                        // Era spenta -> La accendiamo
                        new SwitchOnLampCommand(lampRepository).Execute(LampfromButton.Id);
                    }
                    else
                    {
                        // Era accesa -> La spegniamo
                        new SwitchOffLampCommand(lampRepository).Execute(LampfromButton.Id);
                    }

                    // 4. Ricarichiamo la lista. 
                    // In questo modo, lo XAML rileggerà il nuovo DeviceStatus e 
                    // cambierà il colore del bottone automaticamente!
                    RefreshLampsList();
                }
            }
        }

        private void removeLampButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedLamp != null)
                removeLampButton.IsEnabled = true;

            new RemoveLampCommand(lampRepository).Execute(SelectedLamp.Id);
            RefreshLampsList();
        }
    }
}