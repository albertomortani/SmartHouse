using BlaisePascal.SmartHouse.Application.Devices.HeatDevice.ThermostatDevice.Commands.AddThermostat;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevice.ThermostatDevice.Commands.RemoveThermostat;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.AddThermostat;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.DecreaseDefaultTemperatureThermostat;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.DecreaseTemperatureThermostat;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.IncreaseTemperatureThermostat;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.RemoveThermostat;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.RenameThermostat;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.SetDefaultTemperatureThermostat;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.SetTemperatureThermostat;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.SwitchOffThermostat;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.SwitcOnThermostat;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Dto;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Queries.GetAllThermostats;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Windows;
using System.Windows.Controls;

namespace BlaisePascal.SmartHouse.Wpf.Views
{
    public partial class ThermostatView : UserControl
    {
        private readonly IMediator _mediator;

        public ThermostatView(IMediator mediator)
        {
            InitializeComponent();
            _mediator = mediator;
            RefreshThermostatsList();
        }

        private async void RefreshThermostatsList()
        {
            var selectedId = SelectedThermostat?.Id;

            var result = await _mediator.Send(new GetAllThermostatQuery());

            if (result.IsSuccess)
            {
                var thermostats = result.Value;
                thermostatsList.ItemsSource = thermostats;

                if (selectedId != null && thermostats != null)
                {
                    foreach (var t in thermostats)
                    {
                        if (t.Id == selectedId)
                        {
                            thermostatsList.SelectedItem = t;
                            break;
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show($"Error: {result.Error.Description}", "Query Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private ThermostatDto? SelectedThermostat =>
            thermostatsList?.SelectedItem as ThermostatDto;

        private void thermostatsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            EnableButtons();
        }

        private void EnableButtons()
        {
            if (SelectedThermostat != null)
            {
                removeThermostatButton.IsEnabled = true;
                infoGrid.DataContext = SelectedThermostat;
                inputTemperatureTextBox.Text = "";
                inputNameTextBox.Text = "";

                if (SelectedThermostat.DeviceStatus == "On")
                {
                    decreaseButton.IsEnabled = true;
                    increaseButton.IsEnabled = true;
                    switchOnButton.IsEnabled = false;
                    switchOffButton.IsEnabled = true;
                    setNewTemperatureTextBox.IsReadOnly = false;
                    renameTextBox.IsReadOnly = false;
                    renameTextBox.DataContext = SelectedThermostat;
                    setTemperatureButton.IsEnabled = true;
                    setNewTemperatureTextBox.DataContext = SelectedThermostat;
                }
                else
                {
                    decreaseButton.IsEnabled = false;
                    increaseButton.IsEnabled = false;
                    switchOnButton.IsEnabled = true;
                    switchOffButton.IsEnabled = false;
                    setNewTemperatureTextBox.IsReadOnly = true;
                    renameTextBox.IsReadOnly = true;
                    renameTextBox.DataContext = null;
                    setTemperatureButton.IsEnabled = false;
                    setNewTemperatureTextBox.DataContext = null;
                }
            }
            else
            {
                decreaseButton.IsEnabled = false;
                increaseButton.IsEnabled = false;
                switchOnButton.IsEnabled = false;
                switchOffButton.IsEnabled = false;
                setTemperatureButton.IsEnabled = false;
                setNewTemperatureTextBox.DataContext = null;
                setNewTemperatureTextBox.IsReadOnly = true;
                infoGrid.DataContext = null;
                removeThermostatButton.IsEnabled = false;
                renameTextBox.IsReadOnly = true;
                renameTextBox.DataContext = null;
            }
        }


        private void controllerButton_Click(object sender, RoutedEventArgs e) => ShowController();
        private void creationButton_Click(object sender, RoutedEventArgs e) => ShowCreation();

        private void ShowController()
        {
            controllerStackPanel.Visibility = Visibility.Visible;
            creationStackPanel.Visibility = Visibility.Collapsed;
            controllerButton.IsEnabled = false;
            creationButton.IsEnabled = true;
            thermostatsList.SelectedItem = null;
            inputTemperatureTextBox.Text = "";
            inputNameTextBox.Text = "";
        }

        private void ShowCreation()
        {
            controllerStackPanel.Visibility = Visibility.Collapsed;
            creationStackPanel.Visibility = Visibility.Visible;
            controllerButton.IsEnabled = true;
            creationButton.IsEnabled = false;
            thermostatsList.SelectedItem = null;
        }


        private void inputNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
            => ToggleAddButton();

        private void inputTemperatureTextBox_TextChanged(object sender, TextChangedEventArgs e)
            => ToggleAddButton();

        private void ToggleAddButton()
        {
            addThermostatButton.IsEnabled =
                !string.IsNullOrEmpty(inputNameTextBox.Text) &&
                !string.IsNullOrEmpty(inputTemperatureTextBox.Text);
        }

        private async void addThermostatButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(inputTemperatureTextBox.Text, out int temperature))
            {
                MessageBox.Show("Temperature must be a valid number.", "Input Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Result<Guid> result = await _mediator.Send(
                new AddThermostatCommand(inputNameTextBox.Text, temperature));

            if (result.IsSuccess)
            {
                addThermostatButton.IsEnabled = false;
                inputNameTextBox.Text = "";
                inputTemperatureTextBox.Text = "";
                RefreshThermostatsList();
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Creation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                inputTemperatureTextBox.Clear();
                inputTemperatureTextBox.Focus();
            }
        }

        private async void addDefaultThermostatButton_Click(object sender, RoutedEventArgs e)
        {
            Result<Guid> result = await _mediator.Send(
                new AddThermostatCommand("thermostat", 20));

            if (result.IsSuccess)
            {
                RefreshThermostatsList();
                inputTemperatureTextBox.Text = "";
                inputNameTextBox.Text = "";
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void removeThermostatButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedThermostat == null) return;

            Result result = await _mediator.Send(
                new RemoveThermostatCommand(SelectedThermostat.Id));

            if (result.IsSuccess)
            {
                RefreshThermostatsList();
                inputTemperatureTextBox.Text = "";
                inputNameTextBox.Text = "";
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Removal Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void setNewTemperatureTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            bool hasText = !string.IsNullOrWhiteSpace(setNewTemperatureTextBox.Text);
            setTemperatureButton.IsEnabled = hasText;
            increaseButton.IsEnabled = hasText;
            decreaseButton.IsEnabled = hasText;
        }

        private async void setTemperatureButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedThermostat == null) return;

            if (!int.TryParse(setNewTemperatureTextBox.Text, out int newTemp))
            {
                MessageBox.Show("Please enter a valid numeric value.", "Input Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Result result = await _mediator.Send(
                new SetTemperatureThermostatCommand(SelectedThermostat.Id, newTemp));

            if (result.IsSuccess)
                RefreshThermostatsList();
            else
            {
                MessageBox.Show(result.Error.Code, "Temperature Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                setNewTemperatureTextBox.Clear();
                setNewTemperatureTextBox.Focus();
            }
        }

        private void increaseButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(setNewTemperatureTextBox.Text, out int temp))
                setNewTemperatureTextBox.Text = $"{temp + 1}";
        }

        private void decreaseButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(setNewTemperatureTextBox.Text, out int temp))
                setNewTemperatureTextBox.Text = $"{temp - 1}";
        }

        private async void switchOnButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedThermostat == null) return;

          
            Result result = await _mediator.Send(
                new SwitchOnThermostatCommand(SelectedThermostat.Id));

            if (result.IsSuccess)
                RefreshThermostatsList();
            else
                MessageBox.Show(result.Error.Code, "Activation Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private async void switchOffButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedThermostat == null) return;

            Result result = await _mediator.Send(
                new SwitchOffThermostatCommand(SelectedThermostat.Id));

            if (result.IsSuccess)
                RefreshThermostatsList();
            else
                MessageBox.Show(result.Error.Code, "Deactivation Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void renameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (SelectedThermostat == null || renameTextBox.DataContext == null)
            {
                renameButton.IsEnabled = false;
                return;
            }

            renameButton.IsEnabled = !string.IsNullOrWhiteSpace(renameTextBox.Text) &&
                                     renameTextBox.Text != SelectedThermostat.Name;
        }

        private async void renameButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedThermostat == null) return;

            Result result = await _mediator.Send(
                new RenameThermostatCommand(SelectedThermostat.Id, renameTextBox.Text));

            if (result.IsSuccess)
            {
                renameTextBox.Text = "";
                renameButton.IsEnabled = false;
                RefreshThermostatsList();
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Rename Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}