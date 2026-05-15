using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Commands;
using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Dto;
using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Queries;
using BlaisePascal.SmartHouse.Application.Devices.Luminuos.Lamps.Queries;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.AddLamp;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.RenameLamp;
using BlaisePascal.SmartHouse.Domain.Devices.Door.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.Infrastructure.Repositories.Devices.DoorDevice;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BlaisePascal.SmartHouse.Wpf.Views
{
    /// <summary>
    /// Logica di interazione per DoorView.xaml
    /// </summary>
    public partial class DoorView : UserControl
    {
        private readonly IDoorRepository _doorRepository;
        public DoorView()
        {
            InitializeComponent();
            _doorRepository = new InMemoryDoorRepository();

        }

        private DoorDto? SelectedDoor => doorsList.SelectedItem as DoorDto;

        private void RefreshLampsList()
        {
            var selectedId = SelectedDoor?.Id;
            var lamps = new GetAllDoorQueries(_doorRepository).Execute();
            doorsList.ItemsSource = lamps;

            if (selectedId != null)
            {
                foreach (var l in lamps)
                {
                    if (l.Id == selectedId)
                    {
                        doorsList.SelectedItem = l;
                        break;
                    }
                }
            }
        }

        private void inputNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(inputNameTextBox.Text))
            {
                addDoorButton.IsEnabled = true;
            }
            else
            {
                addDoorButton.IsEnabled = false;
            }
        }

        private void inputPasswordTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(inputNameTextBox.Text))
            {
                addDoorButton.IsEnabled = true;
            }
            else
            {
                addDoorButton.IsEnabled = false;
            }
        }

        private void addDoorButton_Click(object sender, RoutedEventArgs e)
        {
            new AddDoorCommand(_doorRepository).Execute(inputNameTextBox.Text, inputPasswordTextBox.Text);
            addDoorButton.IsEnabled = false;
            inputNameTextBox.Text = "";
            inputPasswordTextBox.Text = "";
            RefreshLampsList();
        }

        private void addDefaultDoorButton_Click(object sender, RoutedEventArgs e)
        {
            new AddDoorCommand(_doorRepository).Execute("door", "1234");
        }

        private void removeDoorButton_Click(object sender, RoutedEventArgs e)
        {
            new RemoveDoorCommand(_doorRepository).Execute(SelectedDoor.Id);
            RefreshLampsList();
            inputPasswordTextBox.Text = "";
            inputNameTextBox.Text = "";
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
            new RenameDoorCommand(_doorRepository).Execute(renameTextBox.Text, SelectedDoor.Id);
            renameTextBox.Text = "";
            renameButton.IsEnabled = false;
            RefreshLampsList();
        }
    }
}
