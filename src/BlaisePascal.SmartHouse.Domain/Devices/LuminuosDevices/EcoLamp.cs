using BlaisePascal.SmartHouse.Domain.Devices.Abstraction;
using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Abstraction;
using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Domain.Devices.LuminuosDevices
{
    public class EcoLamp : AbstractLamp
    {
        public override Brightness DefaultBrigthness { get; protected set; } = Brightness.CreateNew(35);
        public override Brightness MaxBrightness { get; protected set; } = Brightness.CreateNew(75);
        private const int DefaultAutoOffMinutes = 10;
        private const int MinAutoOffMinutes = 1;

        private DateTime? autoOffAtUtc;

        public EcoLamp(Name name) : base(name)
        {

        }

        public EcoLamp(Brightness brightness, Name name) : base(brightness, name)
        {

        }

        public EcoLamp(Guid id, Name name, DeviceStatus status, DateTime creationHour, DateTime lastModified, Brightness brightness) : base(id, name, status, creationHour, lastModified, brightness)
        {

        }
        public override Result SwitchOn()
        {
            EcoSwitchOn(enableAutoOff: false);
            return Result.Success();
        }

        public Result EcoSwitchOn(bool enableAutoOff)
        {
            base.SwitchOn();
            autoOffAtUtc = enableAutoOff
                ? DateTime.UtcNow.AddMinutes(DefaultAutoOffMinutes)
                : null;

            return Result.Success();
        }

        public Result EcoSwitchOn(int autoOffMinutes)
        {
            if (autoOffMinutes < MinAutoOffMinutes)
                throw new ArgumentOutOfRangeException(nameof(autoOffMinutes));

            base.SwitchOn();
            autoOffAtUtc = DateTime.UtcNow.AddMinutes(autoOffMinutes);
            return Result.Success();
        }

        public override Result SetBrightness(Brightness brightness)
        {
            Brightness newBrightness = Brightness.CreateNewEco(brightness.Value);
            base.SetBrightness(newBrightness);
            ResetAutoOffIfNeeded();
            return Result.Success();
        }

        public override Result Brighten(int value)
        {
            AbstractLampValidator.CheckIsOn(DeviceStatus);
            AbstractLampValidator.IsPositive(value);
            Brightness = Brightness.CreateNewEco(Brightness + value);
            LastModified = DateTime.UtcNow;
            ResetAutoOffIfNeeded();
            return Result.Success();
        }

        public override Result Dimmer(int value)
        {
            AbstractLampValidator.CheckIsOn(DeviceStatus);
            AbstractLampValidator.IsPositive(value);
            Brightness = Brightness.CreateNewEco(Brightness - value);
            LastModified = DateTime.UtcNow;
            ResetAutoOffIfNeeded();
            return Result.Success();
        }

        public override Result SwitchOff()
        {
            base.SwitchOff();
            autoOffAtUtc = null;
            return Result.Success();
        }

        public Result EcoSwitchOn()
        {
            if (DeviceStatus == DeviceStatus.On &&
                autoOffAtUtc.HasValue &&
                DateTime.UtcNow >= autoOffAtUtc.Value)
            {
                SwitchOff();
            }

            return Result.Success();
        }

        private Result ResetAutoOffIfNeeded()
        {
            if (autoOffAtUtc.HasValue)
                autoOffAtUtc = DateTime.UtcNow.AddMinutes(DefaultAutoOffMinutes);

            return Result.Success();
        }
    }
}

