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


        public virtual void SwitchOn()
        {
            AbstractDeviceValidator.CheckIsOn(DeviceStatus);
            DeviceStatus = DeviceStatus.On;
            Raise(new DeviceSwitchedOnEvent(Id));   
            LastModified = DateTime.Now;
        }

        public virtual void SwitchOff()
        {
            AbstractDeviceValidator.CheckIsOff(DeviceStatus);
            DeviceStatus = DeviceStatus.Off;
            Raise(new DeviceSwitchedOffEvent(Id));
            LastModified = DateTime.Now;
        }

        public void Rename(Name name)
        {
            if (string.IsNullOrWhiteSpace(name.Value))
            {
                throw new ArgumentException("invalid name");
            }

            Name oldName = Name;
            Name = Name.CreateNew(name.Value);
            Name = name;
        }
    }
}
