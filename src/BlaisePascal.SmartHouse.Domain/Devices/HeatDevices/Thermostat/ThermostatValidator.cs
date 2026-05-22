using BlaisePascal.SmartHouse.Domain.Devices.Abstraction;
using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat
{
    public static class ThermostatValidator
    {
        public static Result CheckIsOn(DeviceStatus deviceStatus)
        {
            if (deviceStatus != DeviceStatus.On)
                return Result.Failure(new Error("ThermostatValidator.CheckIsOn", "cannot modify thermostat when it is off", ErrorType.Validation));
            return Result.Success();
        }
        
        public static Result CheckIsPositive(int value)
        {
            if (value <= 0)
                return Result.Failure(new Error("ThermostatValidator.CheckIsPositive", "cannot modify thermostat when it is off", ErrorType.Validation));
            return Result.Success();
        } 
        
    }
}
