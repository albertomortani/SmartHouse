using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.AddAirConditioner;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.DecreaseTemperatureAirConditioner;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.Dto;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.IncreaseTemperatureAirConditioner;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.RemoveAirConditioner;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.RenameAirConditioner;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.SetDefaultTemperatureAirConditioner;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.SetTemperatureAirConditioner;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.SwitchOffAirConditioner;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.SwitchOnAirConditioner;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Queries.GetAllAirConditioners;
using MediatR;
using System.Windows;
using System.Windows.Controls;

namespace BlaisePascal.SmartHouse.Wpf.Views
{
    /// <summary>
    /// Logica di interazione per AirConditioner.xaml
    /// </summary>
    public partial class AirConditionerView : UserControl
    {
        private readonly IMediator _mediator;

        public AirConditionerView(IMediator mediator)
        {
            InitializeComponent();
            _mediator = mediator;
            RefreshAirConditionersList();
        }

        private async void RefreshAirConditionersList()
        {
            var selectedId = SelectedAirConditioner?.Id;

            var result = await _mediator.Send(new GetAllAirConditionersQuery());

            if (result.IsSuccess)
            {
                var airConditioners = result.Value;
                airConditionersList.ItemsSource = airConditioners;

                if (selectedId != null && airConditioners != null)
                {
                    foreach (var ac in airConditioners)
                    {
                        if (ac.Id == selectedId)
                        {
                            airConditionersList.SelectedItem = ac;
                            break;
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show($"Error: {result.Error.Description}", "Query Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private AirConditionerDto? SelectedAirConditioner => airConditionersList?.SelectedItem as AirConditionerDto;

        private void airConditionersList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            EnableButtons();
        }

        private void EnableButtons()
        {
            if (SelectedAirConditioner != null)
            {
                removeAirConditionerButton.IsEnabled = true;
                infoGrid.DataContext = SelectedAirConditioner;
                inputTemperatureTextBox.Text = "";
                inputNameTextBox.Text = "";

                decreaseTempButton.IsEnabled = true;
                increaseTempButton.IsEnabled = true;
                setNewTemperatureTextBox.IsReadOnly = false;
                renameTextBox.IsReadOnly = false;
                renameTextBox.DataContext = SelectedAirConditioner;
                setTemperatureButton.IsEnabled = true;
                setDefaultTempButton.IsEnabled = true;
                setNewTemperatureTextBox.DataContext = SelectedAirConditioner;

                // Gestione stato pulsanti Switch On / Switch Off
                if (SelectedAirConditioner.DeviceStatus == "On")
                {
                    switchOnButton.IsEnabled = false;
                    switchOffButton.IsEnabled = true;
                }
                else
                {
                    switchOnButton.IsEnabled = true;
                    switchOffButton.IsEnabled = false;
                }
            }
            else
            {
                switchOnButton.IsEnabled = false;
                switchOffButton.IsEnabled = false;

                decreaseTempButton.IsEnabled = false;
                increaseTempButton.IsEnabled = false;
                setTemperatureButton.IsEnabled = false;
                setDefaultTempButton.IsEnabled = false;
                setNewTemperatureTextBox.DataContext = null;
                setNewTemperatureTextBox.IsReadOnly = true;
                infoGrid.DataContext = null;
                removeAirConditionerButton.IsEnabled = false;
                renameTextBox.IsReadOnly = true;
                renameTextBox.DataContext = null;
                renameButton.IsEnabled = false;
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

        private void ShowController()
        {
            controllerStackPanel.Visibility = Visibility.Visible;
            creationStackPanel.Visibility = Visibility.Collapsed;
            controllerButton.IsEnabled = false;
            creationButton.IsEnabled = true;
            airConditionersList.SelectedItem = null;
            inputTemperatureTextBox.Text = "";
            inputNameTextBox.Text = "";
        }

        private void ShowCreation()
        {
            controllerStackPanel.Visibility = Visibility.Collapsed;
            creationStackPanel.Visibility = Visibility.Visible;
            controllerButton.IsEnabled = true;
            creationButton.IsEnabled = false;
            airConditionersList.SelectedItem = null;
        }

        private void inputNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ToggleAddButton();
        }

        private void inputTemperatureTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ToggleAddButton();
        }

        private void ToggleAddButton()
        {
            addAirConditionerButton.IsEnabled = !string.IsNullOrEmpty(inputNameTextBox.Text) &&
                                              !string.IsNullOrEmpty(inputTemperatureTextBox.Text);
        }

        private async void addAirConditionerButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(inputTemperatureTextBox.Text, out int temperature))
            {
                MessageBox.Show("Temperature must be a valid number.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = await _mediator.Send(new AddAirConditionerCommand(inputNameTextBox.Text, temperature));

            if (result.IsSuccess)
            {
                addAirConditionerButton.IsEnabled = false;
                inputNameTextBox.Text = "";
                inputTemperatureTextBox.Text = "";
                RefreshAirConditionersList();
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Creation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                inputTemperatureTextBox.Clear();
                inputTemperatureTextBox.Focus();
            }
        }

        private async void addDefaultAirConditionerButton_Click(object sender, RoutedEventArgs e)
        {
            var result = await _mediator.Send(new AddAirConditionerCommand("Air Conditioner", 22));

            if (result.IsSuccess)
            {
                RefreshAirConditionersList();
                inputTemperatureTextBox.Text = "";
                inputNameTextBox.Text = "";
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void setNewTemperatureTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            bool hasText = !string.IsNullOrWhiteSpace(setNewTemperatureTextBox.Text);
            setTemperatureButton.IsEnabled = hasText;
        }

        private async void setTemperatureButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedAirConditioner == null) return;

            if (!int.TryParse(setNewTemperatureTextBox.Text, out int newTemperature))
            {
                MessageBox.Show("Please enter a valid numeric value.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = await _mediator.Send(new SetTemperatureAirConditionerCommand(SelectedAirConditioner.Id, newTemperature));

            if (result.IsSuccess)
            {
                RefreshAirConditionersList();
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Temperature Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                setNewTemperatureTextBox.Clear();
                setNewTemperatureTextBox.Focus();
            }
        }

        private async void increaseTempButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedAirConditioner == null) return;

            int value = 1;
            var result = await _mediator.Send(new IncreaseTemperatureAirConditionerCommand(SelectedAirConditioner.Id, value));

            if (result.IsSuccess)
            {
                RefreshAirConditionersList();
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Adjustment Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void decreaseTempButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedAirConditioner == null) return;

            int value = 1;
            var result = await _mediator.Send(new DecreaseTemperatureAirConditionerCommand(SelectedAirConditioner.Id, value));

            if (result.IsSuccess)
            {
                RefreshAirConditionersList();
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Adjustment Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void switchOnButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedAirConditioner == null) return;

            var result = await _mediator.Send(new SwitchOnAirConditionerCommand(SelectedAirConditioner.Id));

            if (result.IsSuccess)
            {
                RefreshAirConditionersList();
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Activation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void switchOffButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedAirConditioner == null) return;

            var result = await _mediator.Send(new SwitchOffAirConditionerCommand(SelectedAirConditioner.Id));

            if (result.IsSuccess)
            {
                RefreshAirConditionersList();
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Deactivation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void setDefaultTempButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedAirConditioner == null) return;

            var result = await _mediator.Send(new SetDefaultTemperatureAirConditionerCommand(SelectedAirConditioner.Id));

            if (result.IsSuccess)
            {
                RefreshAirConditionersList();
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Error resetting default", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void removeAirConditionerButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedAirConditioner == null) return;

            var result = await _mediator.Send(new RemoveAirConditionerCommand(SelectedAirConditioner.Id));

            if (result.IsSuccess)
            {
                RefreshAirConditionersList();
                inputTemperatureTextBox.Text = "";
                inputNameTextBox.Text = "";
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Removal Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void renameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (SelectedAirConditioner == null || renameTextBox.DataContext == null)
            {
                renameButton.IsEnabled = false;
                return;
            }

            renameButton.IsEnabled = !string.IsNullOrWhiteSpace(renameTextBox.Text) &&
                                     renameTextBox.Text != SelectedAirConditioner.Name;
        }

        private async void renameButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedAirConditioner == null) return;

            var result = await _mediator.Send(new RenameAirConditionerCommand(SelectedAirConditioner.Id, renameTextBox.Text));

            if (result.IsSuccess)
            {
                renameTextBox.Text = "";
                renameButton.IsEnabled = false;
                RefreshAirConditionersList();
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Rename Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}