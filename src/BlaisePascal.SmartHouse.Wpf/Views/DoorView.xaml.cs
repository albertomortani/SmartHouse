using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Commands.AddDoor;
using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Commands.ChangePassword;
using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Commands.CloseDoor;
using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Commands.LockDoor;
using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Commands.OpenDoor;
using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Commands.RemoveDoor;
using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Commands.RenameDoor;
using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Commands.UnlockDoor;
using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Dto;
using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Queries.GetAllDoors;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.RenameLamp;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace BlaisePascal.SmartHouse.Wpf.Views
{
    public partial class DoorView : UserControl
    {
        private readonly IMediator _mediator;
        private bool _isRefreshing = false; // Flag di sicurezza per evitare conflitti durante il caricamento dei dati

        public DoorView(IMediator mediator)
        {
            InitializeComponent();
            _mediator = mediator;
            Loaded += async (s, e) => await RefreshDoorsList();
        }

        private DoorDto? SelectedDoor => doorsList?.SelectedItem as DoorDto;

        private async Task RefreshDoorsList()
        {
            _isRefreshing = true; // Blocca momentaneamente le validazioni sugli eventi TextChanged
            var selectedId = SelectedDoor?.Id;

            var result = await _mediator.Send(new GetAllDoorsQuery());

            if (result.IsSuccess)
            {
                var doors = result.Value;

                doorsList.SelectionChanged -= doorsList_SelectionChanged;
                doorsList.ItemsSource = doors;
                doorsList.SelectedItem = null;

                if (selectedId != null && doors != null)
                {
                    foreach (var d in doors)
                    {
                        if (d.Id == selectedId)
                        {
                            doorsList.SelectedItem = d;
                            break;
                        }
                    }
                }
                doorsList.SelectionChanged += doorsList_SelectionChanged;
            }
            else
            {
                MessageBox.Show($"Error: {result.Error.Description}", "Query Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            _isRefreshing = false; // Sblocca le validazioni
            EnableButtons();
        }

        private void EnableButtons()
        {
            if (SelectedDoor != null)
            {
                removeDoorButton.IsEnabled = true;
                infoGrid.DataContext = SelectedDoor;

                renameTextBox.IsReadOnly = false;
                renameTextBox.DataContext = SelectedDoor;
                oldPasswordTextBox.IsReadOnly = false;
                newPasswordTextBox.IsReadOnly = false;
                unlockPasswordTextBox.IsReadOnly = false;

                string currentStatus = SelectedDoor.DoorStatus ?? "Closed";

                if (currentStatus.Equals("Open", StringComparison.OrdinalIgnoreCase))
                {
                    openDoorButton.IsEnabled = false;
                    closeDoorButton.IsEnabled = true;
                    lockDoorButton.IsEnabled = false;
                }
                else if (currentStatus.Equals("Closed", StringComparison.OrdinalIgnoreCase))
                {
                    openDoorButton.IsEnabled = true;
                    closeDoorButton.IsEnabled = false;
                    lockDoorButton.IsEnabled = true;
                }
                else if (currentStatus.Equals("Locked", StringComparison.OrdinalIgnoreCase))
                {
                    openDoorButton.IsEnabled = false;
                    closeDoorButton.IsEnabled = false;
                    lockDoorButton.IsEnabled = false;
                }

                unlockButton.IsEnabled = currentStatus.Equals("Locked", StringComparison.OrdinalIgnoreCase) &&
                                         !string.IsNullOrWhiteSpace(unlockPasswordTextBox.Text);
            }
            else
            {
                infoGrid.DataContext = null;
                removeDoorButton.IsEnabled = false;

                renameTextBox.IsReadOnly = true;
                renameTextBox.DataContext = null;
                oldPasswordTextBox.IsReadOnly = true;
                newPasswordTextBox.IsReadOnly = true;
                unlockPasswordTextBox.IsReadOnly = true;

                openDoorButton.IsEnabled = false;
                closeDoorButton.IsEnabled = false;
                lockDoorButton.IsEnabled = false;
                unlockButton.IsEnabled = false;
                renameButton.IsEnabled = false;
                changePasswordButton.IsEnabled = false;
            }
        }

        private void creationButton_Click(object sender, RoutedEventArgs e)
        {
            creationButton.IsEnabled = false;
            controllerButton.IsEnabled = true;
            creationStackPanel.Visibility = Visibility.Visible;
            controllerStackPanel.Visibility = Visibility.Collapsed;
        }

        private void controllerButton_Click(object sender, RoutedEventArgs e)
        {
            creationButton.IsEnabled = true;
            controllerButton.IsEnabled = false;
            creationStackPanel.Visibility = Visibility.Collapsed;
            controllerStackPanel.Visibility = Visibility.Visible;
        }

        private async void openDoorButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedDoor == null) return;
            var result = await _mediator.Send(new OpenDoorCommand(SelectedDoor.Id));
            if (result.IsSuccess) await RefreshDoorsList();
            else MessageBox.Show(result.Error.Description, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private async void closeDoorButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedDoor == null) return;
            var result = await _mediator.Send(new CloseDoorCommand(SelectedDoor.Id));
            if (result.IsSuccess) await RefreshDoorsList();
            else MessageBox.Show(result.Error.Description, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private async void lockDoorButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedDoor == null) return;
            var result = await _mediator.Send(new LockDoorCommand(SelectedDoor.Id));
            if (result.IsSuccess) await RefreshDoorsList();
            else MessageBox.Show(result.Error.Description, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private async void unlockButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedDoor == null) return;
            var result = await _mediator.Send(new UnLockDoorCommand(SelectedDoor.Id, unlockPasswordTextBox.Text));

            if (result.IsSuccess)
            {
                unlockPasswordTextBox.Text = string.Empty;
                await RefreshDoorsList();
            }
            else
            {
                throw new InvalidOperationException($"Unlock failed: {result.Error.Description}");
            }
        }

        private async void renameButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedDoor == null) return;

            Result result = await _mediator.Send(new RenameDoorCommand(SelectedDoor.Id, renameTextBox.Text));

            if (result.IsSuccess)
            {
                renameTextBox.Text = "";
                renameButton.IsEnabled = false;
                RefreshDoorsList();
            }
            else
            {
                MessageBox.Show(result.Error.Code, "Rename Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void changePasswordButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedDoor == null) return;
            var result = await _mediator.Send(new ChangePasswordCommand(SelectedDoor.Id, oldPasswordTextBox.Text, newPasswordTextBox.Text));
            if (result.IsSuccess)
            {
                oldPasswordTextBox.Text = string.Empty;
                newPasswordTextBox.Text = string.Empty;
                await RefreshDoorsList();
            }
            else MessageBox.Show(result.Error.Description, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private async void addDoorButton_Click(object sender, RoutedEventArgs e)
        {
            var result = await _mediator.Send(new AddDoorCommand(inputNameTextBox.Text, inputPasswordTextBox.Text));
            if (result.IsSuccess)
            {
                inputNameTextBox.Text = string.Empty;
                inputPasswordTextBox.Text = string.Empty;
                await RefreshDoorsList();
            }
            else MessageBox.Show(result.Error.Description, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private async void addDefaultDoorButton_Click(object sender, RoutedEventArgs e)
        {
            var result = await _mediator.Send(new AddDoorCommand("Default Door", "1234"));
            if (result.IsSuccess) await RefreshDoorsList();
            else MessageBox.Show(result.Error.Description, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private async void removeDoorButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedDoor == null) return;
            var result = await _mediator.Send(new RemoveDoorCommand(SelectedDoor.Id));
            if (result.IsSuccess) await RefreshDoorsList();
            else MessageBox.Show(result.Error.Description, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void doorsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            EnableButtons();
        }

        private void renameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Se l'applicazione sta aggiornando la lista o la casella di testo ha perso il DataContext, non validare
            if (_isRefreshing || SelectedDoor == null || renameTextBox.DataContext == null)
            {
                renameButton.IsEnabled = false;
                return;
            }

            renameButton.IsEnabled = !string.IsNullOrWhiteSpace(renameTextBox.Text) &&
                                     renameTextBox.Text != SelectedDoor.Name;
        }

        private void unlockPasswordTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (SelectedDoor == null) return;
            string currentStatus = SelectedDoor.DoorStatus ?? "";
            unlockButton.IsEnabled = currentStatus.Equals("Locked", StringComparison.OrdinalIgnoreCase) &&
                                     !string.IsNullOrWhiteSpace(unlockPasswordTextBox.Text);
        }

        private void passwordTextBoxes_TextChanged(object sender, TextChangedEventArgs e)
        {
            changePasswordButton.IsEnabled = SelectedDoor != null && !string.IsNullOrWhiteSpace(oldPasswordTextBox.Text) && !string.IsNullOrWhiteSpace(newPasswordTextBox.Text);
        }

        private void inputNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            addDoorButton.IsEnabled = !string.IsNullOrWhiteSpace(inputNameTextBox.Text) && !string.IsNullOrWhiteSpace(inputPasswordTextBox.Text);
        }

        private void inputPasswordTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            addDoorButton.IsEnabled = !string.IsNullOrWhiteSpace(inputNameTextBox.Text) && !string.IsNullOrWhiteSpace(inputPasswordTextBox.Text);
        }
    }
}