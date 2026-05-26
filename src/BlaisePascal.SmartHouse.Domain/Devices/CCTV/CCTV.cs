using BlaisePascal.SmartHouse.Domain.Devices.Abstraction;
using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.CCTV.ValueObjects;
using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Domain.Devices.CCTV
{
    public class CCTV : AbstractDevice
    {
        public bool IsRecording { get; private set; }

        public int ZoomDefaultStep = 1;
        public Zoom ZoomValue {  get; private set; }
        public Zoom MinZoomValue { get; private set; } = Zoom.CreateNew(CCTVValidator.MinZoom);
        public Zoom MaxZoomValue { get; private set; } = Zoom.CreateNew(CCTVValidator.MaxZoom);
        public Zoom DefaultZoomValue { get; private set; } = Zoom.CreateNew(5);

        public int RotationDefaultStep = 10;
        public Rotation RotationDegrees {  get; private set; }
        public Rotation MinRotationDegrees { get; private set; } = Rotation.CreateNew(CCTVValidator.MinRotationDegrees);
        public Rotation MaxRotationDegrees { get; private set; } = Rotation.CreateNew(CCTVValidator.MaxRotationDegrees);
        public Rotation DefaultRotationDegrees { get; private set; } = Rotation.CreateNew(0);

        public CCTV(Guid id, Name name, DeviceStatus status, bool isRecording, Zoom zoomValue, Rotation rotation, DateTime creation, DateTime lastModified): base(id, name,status, creation, lastModified)
        {
            IsRecording = isRecording;
            ZoomValue = zoomValue;
            RotationDegrees = rotation;
        }

        public CCTV(Name name): base(name)
        {
            IsRecording = true;
            ZoomValue = DefaultZoomValue;
            RotationDegrees = DefaultRotationDegrees;
        }


        public Result SetRotationDegrees()
        {
            CCTVValidator.CheckIsOn(DeviceStatus);
            RotationDegrees = DefaultRotationDegrees;
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }

        public Result SetRotationDegrees(Rotation rotationDegrees)
        {
            CCTVValidator.CheckIsOn(DeviceStatus);
            RotationDegrees = rotationDegrees;
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }

        public Result IncreaseRotationDegrees()
        {
            CCTVValidator.CheckIsOn(DeviceStatus);
            RotationDegrees = Rotation.CreateNew(RotationDegrees + RotationDefaultStep);
            LastModified = DateTime.Now;
            return Result.Success();
        }
        public Result IncreaseRotationDegrees(float value)
        {
            CCTVValidator.CheckIsOn(DeviceStatus);
            CCTVValidator.CheckIsPositive(value);
            RotationDegrees = Rotation.CreateNew(RotationDegrees + value);
            LastModified = DateTime.Now;
            return Result.Success();
        } 

        public Result DecreaseRotationDegrees()
        {
            CCTVValidator.CheckIsOn(DeviceStatus);
            RotationDegrees = Rotation.CreateNew(RotationDegrees - RotationDefaultStep);
            LastModified = DateTime.Now;
            return Result.Success();
        }
        public Result DecreaseRotationDegrees(float value)
        {
            CCTVValidator.CheckIsOn(DeviceStatus);
            CCTVValidator.CheckIsPositive(value);
            RotationDegrees = Rotation.CreateNew(RotationDegrees - value);
            LastModified = DateTime.Now;
            return Result.Success();
        }

        public Result SetZoom()
        {
            CCTVValidator.CheckIsOn(DeviceStatus);
            ZoomValue = DefaultZoomValue;
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }

        public Result SetZoom(Zoom zoom)
        {
            CCTVValidator.CheckIsOn(DeviceStatus);
            ZoomValue = zoom;
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }

        public Result IncreaseZoom()
        {
            CCTVValidator.CheckIsOn(DeviceStatus);
            ZoomValue = Zoom.CreateNew(ZoomValue + ZoomDefaultStep);
            LastModified = DateTime.Now;
            return Result.Success();
        }
        public Result IncreaseZoom(float value)
        {
            CCTVValidator.CheckIsOn(DeviceStatus);
            CCTVValidator.CheckIsPositive(value);
            ZoomValue = Zoom.CreateNew(ZoomValue + value);
            LastModified = DateTime.Now;
            return Result.Success();
        }

        public Result DecreaseZoom()
        {
            CCTVValidator.CheckIsOn(DeviceStatus);
            ZoomValue = Zoom.CreateNew(ZoomValue - ZoomDefaultStep);
            LastModified = DateTime.Now;
            return Result.Success();
        }

        public Result DecreaseZoom(float value)
        {
            CCTVValidator.CheckIsOn(DeviceStatus);
            CCTVValidator.CheckIsPositive(value);
            ZoomValue = Zoom.CreateNew(ZoomValue - value);
            LastModified = DateTime.Now;
            return Result.Success();
        }
        public Result StartRecording()
        {
            CCTVValidator.CheckIsOn(DeviceStatus);
            CCTVValidator.CheckIsRecording(IsRecording);
            IsRecording = true;
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }
        public Result StopRecording()
        {
            CCTVValidator.CheckIsOn(DeviceStatus);
            CCTVValidator.CheckIsNotRecording(IsRecording);
            IsRecording = false;
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }
    }
}
