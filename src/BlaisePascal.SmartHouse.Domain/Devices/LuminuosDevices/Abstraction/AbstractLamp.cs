using BlaisePascal.SmartHouse.Domain.Devices.Abstraction;
using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Domain.Devices.Illumination.Abstraction

{
    public abstract class AbstractLamp: AbstractDevice, IAbstractLamp
    {
        public Brightness MinBrigthness { get; protected set; } = Brightness.CreateNew(0);
        
        public Brightness Brightness { get; protected set; }

        public abstract Brightness DefaultBrigthness { get; protected set; }
        public abstract Brightness MaxBrightness { get; protected set; }

        public AbstractLamp(Name name) : base(name) 
        {
            Brightness = DefaultBrigthness;
        }

        public AbstractLamp(Brightness brightness, Name name) : base(name)
        {
            Brightness = CheckRange(brightness);
        }

        public AbstractLamp(Guid id, Name name, DeviceStatus status, DateTime creationHour, DateTime lastModified, Brightness brightness) : base(id, name, status, creationHour, lastModified)
        {
            Brightness = CheckRange(brightness);
        }

        public virtual Result Brighten(int value)
        {
            var check = AbstractLampValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            var isPositive = AbstractLampValidator.IsPositive(value);
            if (isPositive.IsFailure) return isPositive;

            Brightness = Brightness.CreateNewNormal(Brightness + value);
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }

        public virtual Result Dimmer(int value)
        {
            var check = AbstractLampValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            var isPositive = AbstractLampValidator.IsPositive(value);
            if (isPositive.IsFailure) return isPositive;

            Brightness = Brightness.CreateNewNormal(Brightness - value);
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }

        public virtual Result SetBrightness(Brightness brightness)
        {
            var check = AbstractLampValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            Brightness = Brightness.CreateNewNormal(brightness.Value);
            LastModified = DateTime.UtcNow;
            return Result.Success();
        }

        private Brightness CheckRange(Brightness brightness)
        {
            if (brightness < MinBrigthness)
                return MinBrigthness;

            if (brightness > MaxBrightness)
                return MaxBrightness;

            return brightness;
        }
            
    }
}
