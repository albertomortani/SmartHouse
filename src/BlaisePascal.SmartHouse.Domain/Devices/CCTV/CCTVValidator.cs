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

        public static float RotationValidator(float rotation)
        {
            if (rotation < MinRotationDegrees)
                return MinRotationDegrees;

            if (rotation > MaxRotationDegrees)
                return MaxRotationDegrees;

            return rotation;
        }

        public static float ZoomValidator(float zoom)
        {
            if (zoom < MinZoom)
                return MinZoom  ;

            if (zoom > MaxZoom)
                return  MaxZoom ;

            return zoom;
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
