using BlaisePascal.SmartHouse.Domain.Devices.Abstraction;
using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Domain.Devices.CCTV
{
    public static class CCTVValidator
    {
        public const float MaxRotationDegrees = 90;
        public const float MinRotationDegrees = -90;
        public const float MaxZoom = 10;
        public const float MinZoom = 1;

        public static Result CheckIsOn(DeviceStatus status)
        {
            if (status != DeviceStatus.On)
                return Result.Failure(new Error("CCTVValidator.CheckIsOn", "Cannot modify CCTV when device is off", ErrorType.Problem));
            return Result.Success();
        }

        public static Result CheckIsPositive(float value)
        {
            if (value <= 0)
                return Result.Failure(new Error("CCTVValidator.CheckIsPositive", "Value must be positive", ErrorType.Problem));
            return Result.Success();
        }

        public static Result RotationValidator(float rotation)
        {
            if (rotation < MinRotationDegrees)
                return Result.Success(MinRotationDegrees);

            if (rotation > MaxRotationDegrees)
                return Result.Success(MaxRotationDegrees);

            return Result.Success(rotation);
        }

        public static Result ZoomValidator(float zoom)
        {
            if (zoom < MinZoom)
                return Result.Success(MinZoom);

            if (zoom > MaxZoom)
                return Result.Success(MaxZoom);

            return Result.Success(zoom);
        }

        public static Result CheckIsRecording(bool isRecording)
        {
            if (isRecording)
                return Result.Failure(new Error("CCTVValidator.CheckIsRecording", "CCTV is already recording", ErrorType.Validation));
            return Result.Success();
        }

        public static Result CheckIsNotRecording(bool isRecording)
        {
            if (!isRecording)
                return Result.Failure(new Error("CCTVValidator.CheckIsNotRecording", "CCTV is already not recording", ErrorType.Validation));
            return Result.Success();
        }
    }
}
