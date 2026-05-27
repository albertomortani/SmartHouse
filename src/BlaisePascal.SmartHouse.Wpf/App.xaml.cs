using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Commands.RenameDoor;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.AddLamp;
using BlaisePascal.SmartHouse.Domain.Devices.CCTV.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.Door.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.Infrastructure.Repositories.Devices.CCTVDevice;
using BlaisePascal.SmartHouse.Infrastructure.Repositories.Devices.DoorDevice;
using BlaisePascal.SmartHouse.Infrastructure.Repositories.Devices.HeatDevices.AirConditionerDevice;
using BlaisePascal.SmartHouse.Infrastructure.Repositories.Devices.HeatDevices.ThermostatDevice;
using BlaisePascal.SmartHouse.Infrastructure.Repositories.Devices.LuminuosDevices.LampDevice;
using BlaisePascal.SmartHouse.Wpf.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;

namespace BlaisePascal.SmartHouse.Wpf
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App: System.Windows.Application
    {
        public static IServiceProvider Services { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            var services = new ServiceCollection();

            services.AddLogging();

            services.AddSingleton<ILampRepository, JsonLampRepository>();
            services.AddSingleton<IThermostatRepository, JsonThermostatRepository>();
            services.AddSingleton<IAirConditionerRepository, JsonAirConditionerRepository>();
            services.AddSingleton<IDoorRepository, JsonDoorRepository>();
            services.AddSingleton<ICCTVRepository, JsonCCTVRepository>();

            services.AddSingleton<MainWindow>();
            services.AddSingleton<LampView>();
            services.AddSingleton<DoorView>();
            services.AddSingleton<ThermostatView>();
            services.AddSingleton<AirConditionerView>();

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(AddLampCommand).Assembly));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(RenameDoorCommand).Assembly));

            Services = services.BuildServiceProvider();

          
            var mainWindow = Services.GetRequiredService<MainWindow>();
            mainWindow.Show();

            
            base.OnStartup(e);

        }
    }

}
