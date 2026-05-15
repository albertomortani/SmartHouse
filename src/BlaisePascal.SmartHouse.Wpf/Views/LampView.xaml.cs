using BlaisePascal.SmartHouse.Application.Devices.Luminuos.Lamps.Queries;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.AddLamp;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.RemoveLamp;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.RenameLamp;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.SetBrightnessLamp;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.SwitchOffLamp;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.SwitchOnLamp;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.Lamps.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.Infrastructure.Repositories.InMemory.Devices.LuminousDevices;
using System.Windows;
using System.Windows.Controls;

namespace BlaisePascal.SmartHouse.Wpf.Views
{
    public partial class LampView : UserControl
    {
        private readonly ILampRepository _lampRepository;
        public LampView()
        {
            InitializeComponent();
            _lampRepository = new InMemoryLampRepository();
            RefreshLampsList();
            
        }

        private void RefreshLampsList()
        {
            var selectedId = SelectedLamp?.Id;
            var lamps = new GetAllLampsQuery(_lampRepository).Execute();
            lampsList.ItemsSource = lamps;

            if (selectedId != null)
            {
                foreach (var l in lamps)
                {
                    if (l.Id == selectedId)
                    {
                        lampsList.SelectedItem = l;
                        break;
                    }
                }
            }
        }

        private void controllerButton_Click(object sender, RoutedEventArgs e)
        {
            ShowController();
        }
        private void creationButton_Click(object sender, RoutedEventArgs e)
        {
            ShowCreation();
        }

        private LampDto? SelectedLamp => lampsList?.SelectedItem as LampDto;

        private void lampsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            EnableButtons();
        }

        private void EnableButtons()
        {
            if (SelectedLamp != null)
            {
                removeLampButton.IsEnabled = true;
                infoGrid.DataContext = SelectedLamp;
                inputBrightnessTextBox.Text = "";
                inputNameTextBox.Text = "";

                if (SelectedLamp.DeviceStatus == "On")
                {
                    dimmerButton.IsEnabled = true;
                    brightenButton.IsEnabled = true;
                    switchOnButton.IsEnabled = false;
                    switchOffButton.IsEnabled = true;
                    setNewBrightnessTextBox.IsReadOnly = false;
                    renameTextBox.IsReadOnly = false;
                    renameTextBox.DataContext = SelectedLamp;
                    setBrightnessButton.IsEnabled = true;
                    setNewBrightnessTextBox.DataContext = SelectedLamp;
                }
                else
                {
                    dimmerButton.IsEnabled = false;
                    brightenButton.IsEnabled = false;
                    switchOnButton.IsEnabled = true;
                    switchOffButton.IsEnabled = false;
                    setNewBrightnessTextBox.IsReadOnly = true;
                    renameTextBox.IsReadOnly = true;
                    renameTextBox.DataContext = null;
                    setBrightnessButton.IsEnabled = false;
                    setNewBrightnessTextBox.DataContext = null;
                }
            }
            else
            {
                dimmerButton.IsEnabled = false;
                brightenButton.IsEnabled = false;
                switchOnButton.IsEnabled = false;
                switchOffButton.IsEnabled = false;
                setBrightnessButton.IsEnabled = false;
                setNewBrightnessTextBox.DataContext = null;
                setNewBrightnessTextBox.IsReadOnly = true;
                infoGrid.DataContext = null;
                removeLampButton.IsEnabled = false;
                renameTextBox.IsReadOnly = true;
                renameTextBox.DataContext = null;

            }
        }
        private void ShowController()
        {
            controllerStackPanel.Visibility = Visibility.Visible;
            creationStackPanel.Visibility = Visibility.Collapsed;
            controllerButton.IsEnabled = false;
            creationButton.IsEnabled = true;
            lampsList.SelectedItem = null;
            inputBrightnessTextBox.Text = "";
            inputNameTextBox.Text = "";

        }
        private void ShowCreation()
        {
            controllerStackPanel.Visibility = Visibility.Collapsed;
            creationStackPanel.Visibility = Visibility.Visible;
            controllerButton.IsEnabled = true;
            creationButton.IsEnabled = false;
            lampsList.SelectedItem = null;
        }


        private void inputNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(inputNameTextBox.Text))
            {
                addLampButton.IsEnabled = true;
            }
            else
            {
                addLampButton.IsEnabled = false;
            }
        }

        private void inputBrightnessTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(inputBrightnessTextBox.Text))
            {
                addLampButton.IsEnabled = true;
            }
            else
            {
                addLampButton.IsEnabled = false;
            }
        }

        private void addLampButton_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                int brightness = int.Parse(inputBrightnessTextBox.Text);
                new AddLampCommand(_lampRepository).Execute(inputNameTextBox.Text, brightness);
                addLampButton.IsEnabled = false;
                inputNameTextBox.Text = "";
                inputBrightnessTextBox.Text = "";
                RefreshLampsList();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                inputBrightnessTextBox.Clear();
                inputBrightnessTextBox.Focus();
            }
        }

        private void addDefaultLampButton_Click(object sender, RoutedEventArgs e)
        {
            new AddLampCommand(_lampRepository).Execute("lamp", 50);
            RefreshLampsList();
            inputBrightnessTextBox.Text = "";
            inputNameTextBox.Text = "";
        }


        private void setNewBrightnessTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(setNewBrightnessTextBox.Text))
            {
                setBrightnessButton.IsEnabled = true;
                brightenButton.IsEnabled = true;
                dimmerButton.IsEnabled = true;
            }
            else
            {
                setBrightnessButton.IsEnabled = false;
                brightenButton.IsEnabled = false;
                dimmerButton.IsEnabled = false;
            }
        }

        private void setBrightnessButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var newBrightness = int.Parse(setNewBrightnessTextBox.Text);
                new SetBrightnessLampCommand(_lampRepository).Execute(SelectedLamp.Id, newBrightness);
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
                int brightness = int.Parse(setNewBrightnessTextBox.Text);
                brightness += 10;
                setNewBrightnessTextBox.Text = $"{brightness}";
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                setNewBrightnessTextBox.Focus();
            }
        }

        private void dimmerButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int brightness = int.Parse(setNewBrightnessTextBox.Text);
                brightness -= 10;
                setNewBrightnessTextBox.Text = $"{brightness}";
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                setNewBrightnessTextBox.Focus();
            }
        }

        private void removeLampButton_Click(object sender, RoutedEventArgs e)
        {
            new RemoveLampCommand(_lampRepository).Execute(SelectedLamp.Id);
            RefreshLampsList();
            inputBrightnessTextBox.Text = "";
            inputNameTextBox.Text = "";
        }

        private void switchOnButton_Click(object sender, RoutedEventArgs e)
        {
            new SwitchOnLampCommand(_lampRepository).Execute(SelectedLamp.Id);
            RefreshLampsList();
        }
        private void switchOffButton_Click(object sender, RoutedEventArgs e)
        {
            new SwitchOffLampCommand(_lampRepository).Execute(SelectedLamp.Id);
            RefreshLampsList();
        }


        private void renameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(renameTextBox.Text))
            {
                renameButton.IsEnabled = true;
            }
            else
            {
                renameButton.IsEnabled = false;
            }
        }

        private void renameButton_Click(object sender, RoutedEventArgs e)
        {
            new RenameLampCommand(_lampRepository).Execute(renameTextBox.Text, SelectedLamp.Id);
            renameTextBox.Text = "";
            renameButton.IsEnabled = false;
            RefreshLampsList();
        }

        private void onOffButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedButton = sender as Button;
            var selectedLamp = selectedButton.DataContext as LampDto;
            if (selectedLamp != null)
            {
                if (selectedLamp.DeviceStatus == "On")
                {
                    new SwitchOffLampCommand(_lampRepository).Execute(selectedLamp.Id);
                }
                else
                {
                    new SwitchOnLampCommand(_lampRepository).Execute(selectedLamp.Id);
                }

                RefreshLampsList();
            }
        }
    }
}