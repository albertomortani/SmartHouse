using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Domain.Devices.Abstraction
{
    public static class AbstractDeviceValidator
    {
        public static Result CheckIsOn(DeviceStatus status)
        {
            if (status == DeviceStatus.On)
                return Result.Failure(new Error("AbstractDevice.DeviceValidator", "device is already on ", ErrorType.Problem));

            return Result.Success();
        }

        public static Result CheckIsOff(DeviceStatus status)
        {
            if (status == DeviceStatus.Off)
                return Result.Failure(new Error("AbstractDevice.DeviceValidator", "device is already off ", ErrorType.Problem));

            return Result.Success();
        }
    }
}
