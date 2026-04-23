using BlaisePascal.SmartHouse.Application.Devices.Luminuos.Lamps.Commands;
using BlaisePascal.SmartHouse.Application.Devices.Luminuos.Lamps.Queries;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.Lamps.Commands;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.Lamps.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.Infrastructure.Repositories.InMemory.Devices.LuminousDevices;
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private LampDto? SelectedLamp => lampsList.SelectedItem as LampDto;

        private void EnableButtons()
        {
            if (SelectedLamp != null)
            {
                dimmerButton.IsEnabled = true;
                brightenButton.IsEnabled = true;
                switchOnButton.IsEnabled = true;
                switchOffButton.IsEnabled = true;
                removeLampButton.IsEnabled = true;
                setNewBrightnessTextBox.IsReadOnly = false;
            } else
            {
                dimmerButton.IsEnabled = false;
                brightenButton.IsEnabled = false;
                switchOnButton.IsEnabled = false;
                switchOffButton.IsEnabled = false;
                removeLampButton.IsEnabled = false;
                setNewBrightnessTextBox.IsReadOnly = true;

            }
        }
        private void ShowController()
        {
            renameTextBox.Visibility = Visibility.Visible;
            renameButton.Visibility = Visibility.Visible;
            dimmerBrightenGrid.Visibility = Visibility.Visible;
            setBrightnessButton.Visibility = Visibility.Visible;
            switchOnButton.Visibility = Visibility.Visible;
            switchOffButton.Visibility = Visibility.Visible;
            removeLampButton.Visibility = Visibility.Visible;
        }

        private void ShowCreation()
        {
            renameTextBox.Visibility = Visibility.Collapsed;
            renameButton.Visibility = Visibility.Collapsed;
            dimmerBrightenGrid.Visibility = Visibility.Collapsed;
            setBrightnessButton.Visibility = Visibility.Collapsed;
            switchOnButton.Visibility = Visibility.Collapsed;
            switchOffButton.Visibility = Visibility.Collapsed;
            removeLampButton.Visibility = Visibility.Collapsed;
            creationButton.IsEnabled = false;
            controllerButton.IsEnabled = true;
        }


        //private void inputNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        //{
        //    if (!string.IsNullOrEmpty(inputNameTextBox.Text))
        //    {
        //        addLampButton.IsEnabled = true;
        //    }

        //    else
        //        addLampButton.IsEnabled = false;
        //}

        //private void inputBrightnessTextBox_TextChanged(object sender, TextChangedEventArgs e)
        //{

        //}
        //private void inputNameTextBox_GotFocus(object sender, RoutedEventArgs e)
        //{
        //    lampsList.SelectedItem = null;
        //}

        //private void inputBrightnessTextBox_GotFocus(object sender, RoutedEventArgs e)
        //{
        //    lampsList.SelectedItem = null;
        //}

        //private void addLampButton_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        lampsList.SelectedItem = null;

        //        if (string.IsNullOrEmpty(inputBrightnessTextBox.Text))
        //        {
        //            new AddLampCommand(lampRepository).Execute(inputNameTextBox.Text);

        //        }
        //        else
        //        {
        //            int brightness = int.Parse(inputBrightnessTextBox.Text);
        //            new AddLampCommand(lampRepository).Execute(inputNameTextBox.Text, brightness);
        //        }

        //        inputNameTextBox.Text = "";
        //        inputBrightnessTextBox.Text = "";
        //        addLampButton.IsEnabled = false;
        //        RefreshLampsList();
        //    }

        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        //        inputBrightnessTextBox.Clear();
        //        inputBrightnessTextBox.Focus();
        //    }
        //}

        private void RefreshLampsList()
        {
            lampsList.ItemsSource = new GetAllLampsQuery(lampRepository).Execute();
        }

        //private void lampsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    if (SelectedLamp != null)
        //        ShowControls();

        //    else
        //        HideControls();
        //}

        private void setNewBrightnessTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(setNewBrightnessTextBox.Text))
            {
                setBrightnessButton.IsEnabled = false;
                dimmerButton.IsEnabled = true;
                brightenButton.IsEnabled = true;
            } else
            {
                setBrightnessButton.IsEnabled = true;
                dimmerButton.IsEnabled = false;
                brightenButton.IsEnabled = false;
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
            new BrightenLampCommand(lampRepository).Execute(SelectedLamp.Id, 10);
            setNewBrightnessTextBox.Text = "";
            RefreshLampsList();
        }

        private void dimmerButton_Click(object sender, RoutedEventArgs e)
        {
            new DimmerLampCommand(lampRepository).Execute(SelectedLamp.Id, 10);
            setNewBrightnessTextBox.Text = "";
            RefreshLampsList();
        }

        private void removeLampButton_Click(object sender, RoutedEventArgs e)
        {
            new RemoveLampCommand(lampRepository).Execute(SelectedLamp.Id);
            RefreshLampsList();
        }

        private void creationButton_Click(object sender, RoutedEventArgs e)
        {
            ShowCreation();
        }

        private void controllerButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void lampsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            EnableButtons();
        }
    }
}