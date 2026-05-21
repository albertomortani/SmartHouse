using BlaisePascal.SmartHouse.Domain.Devices.Abstraction;
using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Abstraction;
using BlaisePascal.SmartHouse.SharedKernel;
using System.Security.Cryptography;

namespace BlaisePascal.SmartHouse.Domain.Devices.LuminuosDevices
{
    public class TwoLampDevice: AbstractDevice
    {
        public AbstractLamp FirstLamp { get; private set; }
        public AbstractLamp SecondLamp { get; private set; }
        public DeviceStatus DeviceStatus
        {
            get
            {
                DeviceStatus Status = DeviceStatus.Off;
                
                if (FirstLamp.DeviceStatus == DeviceStatus.On || SecondLamp.DeviceStatus == DeviceStatus.On)
                    return DeviceStatus.On;

                return Status;
            }

            private set { }
        }


        public TwoLampDevice(AbstractLamp firstLamp, AbstractLamp secondLamp, Name name): base(name)
        {
            FirstLamp = firstLamp;
            SecondLamp = secondLamp;
        }


        public override Result SwitchOn()
        {
            if(FirstLamp.DeviceStatus == DeviceStatus.Off)
                FirstLamp.SwitchOn();

            if(SecondLamp.DeviceStatus == DeviceStatus.Off)
                SecondLamp.SwitchOn();  

            return Result.Success();
        }

        public Result SwitchLampOn(Guid id)
        {
            if (FirstLamp.Id == id) 
            {
                FirstLamp.SwitchOn();
            }
            else if(SecondLamp.Id == id)
            {
                SecondLamp.SwitchOn();
            }
            else
            {
                throw new ArgumentException("non valid id");
            }

            return Result.Success();
        }

        public Result SwitchLampOn(string name)
        {
            if (FirstLamp.Name == name)
            {
                FirstLamp.SwitchOn();
            }
            else if (SecondLamp.Name == name)
            {
                SecondLamp.SwitchOn();
            } else
            {
                throw new ArgumentException("non valid name");
            }

            return Result.Success();
        }

        public Result EcoSwitchOn(Guid id)
        {
            if (FirstLamp.Id == id && FirstLamp is EcoLamp firstLamp)
            {
                firstLamp.EcoSwitchOn();
            } else if(SecondLamp.Id == id && SecondLamp is EcoLamp secondLamp)
            {
                secondLamp.EcoSwitchOn();
            } else
            {
                throw new ArgumentException("not valid id");
            }

            return Result.Success();
        }

        public Result EcoSwitchOnLamp(string name)
        {
            if (FirstLamp.Name == name && FirstLamp is EcoLamp firstLamp)
            {
                firstLamp.EcoSwitchOn();
            }
            else if (SecondLamp.Name == name && SecondLamp is EcoLamp secondLamp)
            {
                secondLamp.EcoSwitchOn();
            }
            else
            {
                throw new ArgumentException("not valid name");
            }

            return Result.Success();
        }

        public Result EcoSwitchOnLamp(Guid id, int timer)
        {
            if (FirstLamp.Id == id && FirstLamp is EcoLamp firstLamp)
            {
                firstLamp.EcoSwitchOn(timer);
            }
            else if (SecondLamp.Id == id && SecondLamp is EcoLamp secondLamp)
            {
                secondLamp.EcoSwitchOn(timer);
            }
            else
            {
                throw new ArgumentException("not valid id");
            }

            return Result.Success();
        }

        public Result EcoSwitchOnLamp(string name, int timer)
        {
            if (FirstLamp.Name == name && FirstLamp is EcoLamp firstLamp)
            {
                firstLamp.EcoSwitchOn(timer);
            }
            else if (SecondLamp.Name == name && SecondLamp is EcoLamp secondLamp)
            {
                secondLamp.EcoSwitchOn(timer);
            }
            else
            {
                throw new ArgumentException("not valid name");
            }

            return Result.Success();
        }

        public override Result SwitchOff()
        {
            if(FirstLamp.DeviceStatus == DeviceStatus.On)
                FirstLamp.SwitchOff();

            if(SecondLamp.DeviceStatus == DeviceStatus.On)
                SecondLamp.SwitchOff();

            return Result.Success();
        }

        public Result SwitchLampOff(Guid id)
        {
            if (FirstLamp.Id == id)
            {
                FirstLamp.SwitchOff();
            }
            else if (SecondLamp.Id == id)
            {
                SecondLamp.SwitchOff();
            }
            else
            {
                throw new ArgumentException("non valid id");
            }

            return Result.Success();
        }

        public Result SwitchLampOff(Name name)
        {
            if (FirstLamp.Name == name)
            {
                FirstLamp.SwitchOff();
            }
            else if (SecondLamp.Name == name)
            {
                SecondLamp.SwitchOff();
            } else
            {
                throw new ArgumentException("non valid name");
                
            }

            return Result.Success();
        }

        public Result SetBothLampsBrightness(Brightness newBrightness)
        {
            FirstLamp.SetBrightness(newBrightness);
            SecondLamp.SetBrightness(newBrightness);
            return Result.Success();    
        }

        public Result SetLampBrightness(Guid id, Brightness newBrightness)
        {
            if(FirstLamp.Id == id)
            {
                FirstLamp.SetBrightness(newBrightness);
            }
            else if(SecondLamp.Id == id)
            {
                SecondLamp.SetBrightness(newBrightness);
            } else
            {
                throw new ArgumentException("non valid id");
            }

            return Result.Success();
        }

        public Result SetLampBrightness(Name name, Brightness newBrightness)
        {
            if (FirstLamp.Name == name)
            {
                FirstLamp.SetBrightness(newBrightness);
            }
            else if (SecondLamp.Name == name)
            {
                SecondLamp.SetBrightness(newBrightness);
            }
            else
            {
                throw new ArgumentException("non valid name");
            }

            return Result.Success();
        }

        public Result BrightenBothLamps(int value)
        {
            FirstLamp.Brighten(value);
            SecondLamp.Brighten(value);
            return Result.Success();
        }

        public Result BrightenLamp(Guid id, int step)
        {

            if (FirstLamp.Id == id)
            {
                FirstLamp.Brighten(step);
            }
            else if (SecondLamp.Id == id)
            {
                SecondLamp.Brighten(step);
            }
            else
            {
                throw new ArgumentException("not valid id");
            }

            return Result.Success();
        }


        public Result BrightenLamp(Name name, int step)
        {

            if (FirstLamp.Name == name)
            {
                FirstLamp.Brighten(step);
            }
            else if (SecondLamp.Name == name)
            {
                SecondLamp.Brighten(step);
            } else
            {
                throw new ArgumentException("not valid name");
            }

            return Result.Success();
        }


        public Result DimmerBothLamps(int step)
        {
            FirstLamp.Dimmer(step);
            SecondLamp.Dimmer(step);
            return Result.Success();
        }

        public Result DimmerLamp(Guid id, int step)
        {

            if (FirstLamp.Id == id)
            {
                FirstLamp.Dimmer(step);
            }
            else if (SecondLamp.Id == id)
            {
                SecondLamp.Dimmer(step);
            }
            else
            {
                throw new ArgumentException("not valid id");
            }

            return Result.Success();
        }


        public Result DimmerLamp(Name name, int step)
        {

            if (FirstLamp.Name == name)
            {
                FirstLamp.Dimmer(step);
            }
            else if (SecondLamp.Name == name)
            {
                SecondLamp.Dimmer(step);
            }
            else
            {
                throw new ArgumentException("not valid name");
            }

            return Result.Success();
        }
    }
}
