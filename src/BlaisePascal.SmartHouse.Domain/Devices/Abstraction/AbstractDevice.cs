using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.Events;
using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Domain.Devices.Abstraction
{
    public abstract class AbstractDevice: Entity, IDevice
    {
        public Name Name { get; protected set; }
        public Guid Id { get; protected set; }
        public virtual DeviceStatus DeviceStatus { get; protected set; }
        public DateTime CreationHour { get; protected set; }
        public DateTime LastModified { get; protected set; }

        public AbstractDevice(Name name)
        {            
            Name = name;
            Id = Guid.NewGuid();
            CreationHour = DateTime.Now;
            DeviceStatus = DeviceStatus.On;
            LastModified = DateTime.Now;
        }

        public AbstractDevice(Guid id, Name name, DeviceStatus status, DateTime creationHour, DateTime lastModified)
        {
            Id = id;
            Name = name;
            DeviceStatus = status;
            CreationHour = creationHour;
            LastModified = lastModified;
        }


        public virtual Result SwitchOn()
        {
            var check = AbstractDeviceValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            DeviceStatus = DeviceStatus.On;
            Raise(new DeviceSwitchedOnEvent(Id));
            LastModified = DateTime.Now;
            return Result.Success();
        }

        public virtual Result SwitchOff()
        {
            var check = AbstractDeviceValidator.CheckIsOff(DeviceStatus);
            if (check.IsFailure) return check;

            DeviceStatus = DeviceStatus.Off;
            Raise(new DeviceSwitchedOffEvent(Id));
            LastModified = DateTime.Now;
            return Result.Success();
        }

        public Result Rename(Name name)
        {
            if (string.IsNullOrWhiteSpace(name.Value))
            {
                throw new ArgumentException("invalid name");
            }

            Name oldName = Name;
            Name = Name.CreateNew(name.Value);
            Name = name;
            return Result.Success();
        }
    }
}
