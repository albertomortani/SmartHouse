using BlaisePascal.SmartHouse.Domain.Devices.Abstraction;
using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Domain.Devices.Illumination.Abstraction
{
    public static class AbstractLampValidator
    {
        public static Result CheckIsOn(DeviceStatus status)
        {
            if (status != DeviceStatus.On)
                return Result.Failure(new Error("AbstractLampValidator.CheckIsOn", "Lamp is already on", ErrorType.Failure));

            return Result.Success();
        }

        public static Result<int> IsPositive(int value)
        {
            if (value <= 0)
                return Result.Failure<int>(new Error("AbstractLampValidator.IsPositive", "Lamp is already on", ErrorType.Failure));

            return Result.Success(value);
        }
    }
}
