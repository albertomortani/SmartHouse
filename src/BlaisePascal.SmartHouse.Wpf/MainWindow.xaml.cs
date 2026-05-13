using BlaisePascal.SmartHouse.Application.Devices.Luminuos.Lamps.Commands;
using BlaisePascal.SmartHouse.Application.Devices.Luminuos.Lamps.Queries;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.Lamps.Commands;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.Lamps.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.Infrastructure.Repositories.InMemory.Devices.LuminousDevices;
using System.Drawing;
using System.Windows;
using System.Windows.Controls;

namespace BlaisePascal.SmartHouse.Wpf
{
    public partial class MainWindow : Window
    {
        private readonly ILampRepository lampRepository;
        public MainWindow()
        {
            InitializeComponent();
            lampRepository = new InMemoryLampRepository();
            RefreshLampsList();
        }
        private void RefreshLampsList()
        {
            var selectedId = SelectedLamp?.Id;
            var lamps = new GetAllLampsQuery(lampRepository).Execute();
            lampsList.ItemsSource = lamps;

            if (selectedId != null)
            {
                foreach(var l in lamps)
                {
                    if(l.Id == selectedId)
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

        private LampDto? SelectedLamp => lampsList.SelectedItem as LampDto;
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
                

                if (SelectedLamp.DeviceStatus == "On")
                {
                    dimmerButton.IsEnabled = true;
                    brightenButton.IsEnabled = true;
                    switchOnButton.IsEnabled = false;
                    switchOffButton.IsEnabled = true;
                    setNewBrightnessTextBox.IsReadOnly = false;
                    renameTextBox.IsReadOnly = false;
                    renameTextBox.DataContext = SelectedLamp;
                    setNewBrightnessTextBox.DataContext = SelectedLamp;
                }
                else
                {
                    renameTextBox.DataContext = null;
                    setNewBrightnessTextBox.DataContext = null;
                    dimmerButton.IsEnabled = false;
                    brightenButton.IsEnabled = false;
                    switchOnButton.IsEnabled = true;
                    switchOffButton.IsEnabled = false;
                }
            }  else
            {
                renameTextBox.DataContext = null;
                setNewBrightnessTextBox.DataContext = null;
                infoGrid.DataContext = null;
                dimmerButton.IsEnabled = false;
                brightenButton.IsEnabled = false;
                switchOnButton.IsEnabled = false;
                switchOffButton.IsEnabled = false;
                removeLampButton.IsEnabled = false;
                setNewBrightnessTextBox.IsReadOnly = true;
                renameTextBox.IsReadOnly = true;

            }
        }
        private void ShowController()
        {
            controllerStackPanel.Visibility = Visibility.Visible;
            creationGrid.Visibility = Visibility.Collapsed;
            controllerButton.IsEnabled = false;
            creationButton.IsEnabled = true;
            lampsList.SelectedItem = null;

        }
        private void ShowCreation()
        {
            controllerStackPanel.Visibility = Visibility.Collapsed;
            creationGrid.Visibility = Visibility.Visible;
            controllerButton.IsEnabled = true;
            creationButton.IsEnabled = false;
            lampsList.SelectedItem = null;
        }


        private void inputNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(inputNameTextBox.Text) && !string.IsNullOrEmpty(inputBrightnessTextBox.Text))
            {
                addLampButton.IsEnabled = true;
            } else
            {
                addLampButton.IsEnabled = false;
            }
        }

        private void inputBrightnessTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(inputNameTextBox.Text) && !string.IsNullOrEmpty(inputBrightnessTextBox.Text))
            {
                addLampButton.IsEnabled = true;
            } else
            {
                addLampButton.IsEnabled = false;
            }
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
                int brightness = int.Parse(inputBrightnessTextBox.Text);
                new AddLampCommand(lampRepository).Execute(inputNameTextBox.Text, brightness);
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

        private void inputDefaultNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(inputDefaultNameTextBox.Text))
            {
                addDefaultLampButton.IsEnabled = true;
            }
            else
                addDefaultLampButton.IsEnabled = false;
        }

        private void inputDefaultNameTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            lampsList.SelectedItem = null;
        }

        private void addDefaultLampButton_Click(object sender, RoutedEventArgs e)
        {
            new AddLampCommand(lampRepository).Execute(inputDefaultNameTextBox.Text);
            inputDefaultNameTextBox.Text = "";
            addDefaultLampButton.IsEnabled = false;
            RefreshLampsList();
        }



        private void setNewBrightnessTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(setNewBrightnessTextBox.Text))
            {
                setBrightnessButton.IsEnabled = true;
                dimmerButton.IsEnabled = false;
                brightenButton.IsEnabled = false;
            } else
            {
                setBrightnessButton.IsEnabled = false;
                dimmerButton.IsEnabled = true;
                brightenButton.IsEnabled = true;
            }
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
            int brightness = int.Parse(setNewBrightnessTextBox.Text);
            brightness += 10;
            setNewBrightnessTextBox.Text = $"{brightness}";
            IsEnabled = true;
        }

        private void dimmerButton_Click(object sender, RoutedEventArgs e)
        {
            int brightness = int.Parse(setNewBrightnessTextBox.Text);
            brightness -= 10;
            setNewBrightnessTextBox.Text = $"{brightness}";
            IsEnabled = true;
        }



        private void removeLampButton_Click(object sender, RoutedEventArgs e)
        {
            new RemoveLampCommand(lampRepository).Execute(SelectedLamp.Id);
            RefreshLampsList();
        }

        private void switchOnButton_Click(object sender, RoutedEventArgs e)
        {
            new SwitchOnLampCommand(lampRepository).Execute(SelectedLamp.Id);
            RefreshLampsList();
        }
        private void switchOffButton_Click(object sender, RoutedEventArgs e)
        {
            new SwitchOffLampCommand(lampRepository).Execute(SelectedLamp.Id);
            RefreshLampsList();
        }

        private void renameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if(!string.IsNullOrWhiteSpace(renameTextBox.Text))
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
            new RenameLampCommand(lampRepository).Execute(renameTextBox.Text, SelectedLamp.Id);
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
                    new SwitchOffLampCommand(lampRepository).Execute(selectedLamp.Id);
                }
                else
                {
                    new SwitchOnLampCommand(lampRepository).Execute(selectedLamp.Id);
                }

                RefreshLampsList();
            }
        }
    }
}