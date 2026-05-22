using BlaisePascal.SmartHouse.Domain.Devices.Abstraction;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.ValueObjects;
using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner
{
    public static class AirConditionerValidator
    {
        public static Result CheckIsOn(DeviceStatus status)
        {
            if (status != DeviceStatus.On)
                return Result.Failure(new Error("AirConditionerValidator.CheckIsOn", "Cannot modify air conditioner when it is off", ErrorType.Validation));
            return Result.Success();
        }

        public static Result CheckIsPositive(int value)
        {
            if (value <= 0)
                return Result.Failure(new Error("AirConditionerValidator.CheckIsPositive", "Value must be greater than 0", ErrorType.Validation));
            return Result.Success();


        }
    }
}
