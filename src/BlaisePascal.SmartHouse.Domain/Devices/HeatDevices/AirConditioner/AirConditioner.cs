using BlaisePascal.SmartHouse.Domain.Devices.Abstraction;
using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.ValueObjects;
using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner
{
    public sealed class AirConditioner: AbstractDevice, IHeatDevices
    {
        public Temperature Temperature { get; private set; }
        public Temperature MinTemperature { get; private set; } = Temperature.CreateNewMin(TemperatureType.AIR_CONDITIONER);
        public Temperature MaxTemperature { get; private set; } = Temperature.CreateNewMax(TemperatureType.AIR_CONDITIONER);
        public Temperature DefaultTemperature { get; private set; } = Temperature.CreateNewDefault(TemperatureType.AIR_CONDITIONER);
        public int DefaultStep { get; private set; } = 5;

        public AirConditioner(Name name, Temperature initialTemperature) : base(name)
        {
            Temperature = Temperature.AirConditionerCreateNew(initialTemperature.Value);
        }

        public AirConditioner(Name name) : base(name)
        {
            Temperature = DefaultTemperature;
        }

        public AirConditioner(Guid id, Name name, DeviceStatus deviceStatus, DateTime creationHour, DateTime lastModified, Temperature initialTemperature) : base(id, name, deviceStatus, creationHour, lastModified)
        {
            Temperature = Temperature.AirConditionerCreateNew(initialTemperature.Value);
        }

        public Result SetTemperature(Temperature temperature)
        {
            var check = AirConditionerValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            Temperature = Temperature.AirConditionerCreateNew(temperature.Value);
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }

        public Result SetTemperature()
        {
            var check = AirConditionerValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            Temperature = DefaultTemperature;
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }

        public Result IncreaseTemperature()
        {
            var check = AirConditionerValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            Temperature = Temperature.AirConditionerCreateNew(Temperature + DefaultStep);
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }

        public Result IncreaseTemperature(int value)
        {
            var check = AirConditionerValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            var isPositive = AirConditionerValidator.CheckIsPositive(value);
            if (isPositive.IsFailure) return isPositive;

            Temperature = Temperature.AirConditionerCreateNew(Temperature + value);
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }

        public Result DecreaseTemperature()
        {
            var check = AirConditionerValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            Temperature = Temperature.AirConditionerCreateNew(Temperature - DefaultStep);
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }

        public Result DecreaseTemperature(int value)
        {
            var check = AirConditionerValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            var isPositive = AirConditionerValidator.CheckIsPositive(value);
            if (isPositive.IsFailure) return isPositive;

            Temperature = Temperature.AirConditionerCreateNew(Temperature - value);
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }
    }
}
