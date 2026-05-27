using BlaisePascal.SmartHouse.Domain.Devices.Abstraction;
using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.Door;
using BlaisePascal.SmartHouse.Domain.Devices.Door.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.ValueObjects;
using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat
{
    public class Thermostat : AbstractDevice, IHeatDevices
    {
        public Temperature Temperature { get; private set; }
        public Temperature MinTemperature { get; private set; } = Temperature.CreateNewMin(TemperatureType.THERMOSTAT);
        public Temperature MaxTemperature { get; private set; } = Temperature.CreateNewMax(TemperatureType.THERMOSTAT);
        public Temperature DefaultTemperature { get; private set; } = Temperature.CreateNewDefault(TemperatureType.THERMOSTAT);
        public int DefaultStep { get; private set; } = 4;

        public Thermostat(Name name, Temperature initialTemperature) : base(name)
        {
            Temperature = Temperature.ThermostatCreateNew(initialTemperature.Value);
        }

        public Thermostat(Name name) : base(name)
        {
            Temperature = DefaultTemperature;
        }

        public Thermostat(Guid id, Name name, DeviceStatus deviceStatus, DateTime creationHour, DateTime lastModified, Temperature initialTemperature) : base(id, name, deviceStatus, creationHour, lastModified)
        {
            Temperature = Temperature.ThermostatCreateNew(initialTemperature.Value);
        }

        public Result SetTemperature(Temperature temperature)
        {
            var check = ThermostatValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            Temperature = Temperature.ThermostatCreateNew(temperature.Value);
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }

        public Result SetTemperature()
        {
            var check = ThermostatValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            Temperature = DefaultTemperature;
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }

        public Result IncreaseTemperature()
        {
            var check = ThermostatValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            Temperature = Temperature.ThermostatCreateNew(Temperature + DefaultStep);
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }

        public Result IncreaseTemperature(int value)
        {
            var check = ThermostatValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            var isPositive = ThermostatValidator.CheckIsPositive(value);
            if (isPositive.IsFailure) return isPositive;

            Temperature = Temperature.ThermostatCreateNew(Temperature + value);
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }

        public Result DecreaseTemperature()
        {
            var check = ThermostatValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            Temperature = Temperature.ThermostatCreateNew(Temperature - DefaultStep);
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }

        public Result DecreaseTemperature(int value)
        {
            var check = ThermostatValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            var isPositive = ThermostatValidator.CheckIsPositive(value);
            if (isPositive.IsFailure) return isPositive;

            Temperature = Temperature.ThermostatCreateNew(Temperature - value);
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }
    }
}
