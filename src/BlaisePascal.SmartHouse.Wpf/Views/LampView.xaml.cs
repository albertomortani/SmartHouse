using BlaisePascal.SmartHouse.Application.Devices.Luminuos.Lamps.Queries;
using BlaisePascal.SmartHouse.Application.Devices.Luminuos.Lamps.Queries.GetAllLamps;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.AddLamp;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.RemoveLamp;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.RenameLamp;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.SetBrightnessLamp;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.SwitchOffLamp;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.SwitchOnLamp;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.Lamps.Dto;
using BlaisePascal.SmartHouse.SharedKernel; 
using MediatR;
using System;
using System.Threading;
using System.Windows;
using System.Windows.Controls;

namespace BlaisePascal.SmartHouse.Wpf.Views
{
    public partial class LampView : UserControl
    {
        private readonly IMediator _mediator;

        public LampView(IMediator mediator)
        {
            InitializeComponent();
            _mediator = mediator;
            RefreshLampsList();
        }

        private async void RefreshLampsList()
        {
            var selectedId = SelectedLamp?.Id;

            var result = await _mediator.Send(new GetAllLampsQuery());

            if (result.IsSuccess)
            {
                var lamps = result.Value;
                lampsList.ItemsSource = lamps;

                if (selectedId != null && lamps != null)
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
            else
            {
                MessageBox.Show($"Error: {result.Error.Description}", "Query Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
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
            ToggleAddButton();
        }

        private void inputBrightnessTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ToggleAddButton();
        }

        private void ToggleAddButton()
        {
            addLampButton.IsEnabled = !string.IsNullOrEmpty(inputNameTextBox.Text) &&
                                      !string.IsNullOrEmpty(inputBrightnessTextBox.Text);
        }

        private async void addLampButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(inputBrightnessTextBox.Text, out int brightness))
            {
                MessageBox.Show("Brightness must be a valid number.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Result<Guid> result = await _mediator.Send(new AddLampCommand(inputNameTextBox.Text, brightness));

            if (result.IsSuccess)
            {
                addLampButton.IsEnabled = false;
                inputNameTextBox.Text = "";
                inputBrightnessTextBox.Text = "";
                RefreshLampsList();
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Creation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                inputBrightnessTextBox.Clear();
                inputBrightnessTextBox.Focus();
            }
        }

        private async void addDefaultLampButton_Click(object sender, RoutedEventArgs e)
        {
            Result<Guid> result = await _mediator.Send(new AddLampCommand("lamp", 50));

            if (result.IsSuccess)
            {
                RefreshLampsList();
                inputBrightnessTextBox.Text = "";
                inputNameTextBox.Text = "";
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void setNewBrightnessTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            bool hasText = !string.IsNullOrWhiteSpace(setNewBrightnessTextBox.Text);
            setBrightnessButton.IsEnabled = hasText;
            brightenButton.IsEnabled = hasText;
            dimmerButton.IsEnabled = hasText;
        }

        private async void setBrightnessButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedLamp == null) return;

            if (!int.TryParse(setNewBrightnessTextBox.Text, out int newBrightness))
            {
                MessageBox.Show("Please enter a valid numeric value.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Result result = await _mediator.Send(new SetBrightnessLampCommand(SelectedLamp.Id, newBrightness));

            if (result.IsSuccess)
            {
                RefreshLampsList();
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Brightness Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                setNewBrightnessTextBox.Clear();
                setNewBrightnessTextBox.Focus();
            }
        }

        private void brightenButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(setNewBrightnessTextBox.Text, out int brightness))
            {
                brightness += 10;
                setNewBrightnessTextBox.Text = $"{brightness}";
            }
        }

        private void dimmerButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(setNewBrightnessTextBox.Text, out int brightness))
            {
                brightness -= 10;
                setNewBrightnessTextBox.Text = $"{brightness}";
            }
        }

        private async void removeLampButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedLamp == null) return;

            Result result = await _mediator.Send(new RemoveLampCommand(SelectedLamp.Id));

            if (result.IsSuccess)
            {
                RefreshLampsList();
                inputBrightnessTextBox.Text = "";
                inputNameTextBox.Text = "";
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Removal Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void switchOnButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedLamp == null) return;

            Result result = await _mediator.Send(new SwitchOnLampCommand(SelectedLamp.Id));
            if (result.IsSuccess)
            {
                RefreshLampsList();
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Activation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void switchOffButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedLamp == null) return;

            Result result = await _mediator.Send(new SwitchOffLampCommand(SelectedLamp.Id));
            if (result.IsSuccess)
            {
                RefreshLampsList();
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Deactivation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void renameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (SelectedLamp == null || renameTextBox.DataContext == null)
            {
                renameButton.IsEnabled = false;
                return;
            }

            renameButton.IsEnabled = !string.IsNullOrWhiteSpace(renameTextBox.Text) &&
                                     renameTextBox.Text != SelectedLamp.Name;
        }

        private async void renameButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedLamp == null) return;

            Result result = await _mediator.Send(new RenameLampCommand(SelectedLamp.Id, renameTextBox.Text));

            if (result.IsSuccess)
            {
                renameTextBox.Text = "";
                renameButton.IsEnabled = false;
                RefreshLampsList();
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Rename Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void onOffButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button selectedButton && selectedButton.DataContext is LampDto selectedLamp)
            {
                Result result = selectedLamp.DeviceStatus == "On"
                    ? await _mediator.Send(new SwitchOffLampCommand(selectedLamp.Id))
                    : await _mediator.Send(new SwitchOnLampCommand(selectedLamp.Id));

                if (result.IsSuccess)
                {
                    RefreshLampsList();
                }
                else
                {
                    MessageBox.Show(result.Error.Code, "Toggle Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}