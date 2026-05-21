using BlaisePascal.SmartHouse.Domain.Devices.Abstraction;
using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Abstraction;
using BlaisePascal.SmartHouse.SharedKernel;
using System.Reflection.Metadata.Ecma335;

namespace BlaisePascal.SmartHouse.Domain.Devices.LuminuosDevices
{

    public class LampsRow: AbstractDevice
    {
        public List<AbstractLamp> Lamps { get; private set; }

        public override DeviceStatus DeviceStatus {
            get
            {
                DeviceStatus lampsStatus = DeviceStatus.Off;

                if (Lamps.Count == 0)
                {
                    lampsStatus = DeviceStatus.Off;
                }
                
                foreach (AbstractLamp lamp in Lamps)
                {
                    if (lamp.DeviceStatus == DeviceStatus.On)
                    {
                        lampsStatus = DeviceStatus.On;
                        break;
                    }
                }
                
                return lampsStatus;
            }
            protected set { }
        }



        public LampsRow(Name name): base(name)
        {
            Lamps = new List<AbstractLamp>();
        }

        public LampsRow(List<AbstractLamp> lamps, Name name): base(name)
        {
            Lamps = lamps;
        }



        public override Result SwitchOn()
        {
            foreach (AbstractLamp lamp in Lamps)
            {
                lamp.SwitchOn();
            }
            
            return Result.Success();
        }

        public Result SwitchOn(Guid id)
        {
            bool foundLamp = false;
            foreach (AbstractLamp lamp in Lamps)
            {
                if (lamp.Id == id)
                {
                    lamp.SwitchOn();
                    foundLamp = true;
                }
            }
            if (foundLamp == false)
            {
                throw new ArgumentException("not valid id");
            }

            return Result.Success();
        }

        public Result SwitchOn(string name)
        {
            bool foundLamp = false;
            foreach (AbstractLamp lamp in Lamps)
            {
                if (lamp.Name == name)
                {
                    lamp.SwitchOn();
                    foundLamp = true;
                }
            }
            if (foundLamp == false)
            {
                throw new ArgumentException("not valid name");
            }

            return Result.Success();
        }

        public override Result SwitchOff()
        {
            foreach (AbstractLamp lamp in Lamps)
            {
                lamp.SwitchOff();
            }

            return Result.Success();
        }

        public Result SwitchOff(Guid id)
        {
            bool foundLamp = false;
            foreach (AbstractLamp lamp in Lamps)
            {
                if (lamp.Id == id)
                {
                    lamp.SwitchOff();
                    foundLamp = true;
                }
            }
            if (foundLamp == false)
            {
                throw new ArgumentException("not valid id");
            }

            return Result.Success();
        }

        public Result SwitchOff(string name)
        {
            bool foundLamp = false;
            foreach (AbstractLamp lamp in Lamps)
            {
                if (lamp.Name == name)
                {
                    lamp.SwitchOff();
                    foundLamp = true;
                }
            }
            if (foundLamp == false)
            {
                throw new ArgumentException("not valid name");
            }

            return Result.Success();
        }

        public Result AddLamp(AbstractLamp lamp)
        {
            Lamps.Add(lamp);
            return Result.Success();
        }

        public Result AddLampInPosition(AbstractLamp lamp, int position)
        {

            while (Lamps.Count < LampValidator.IsPositionValid(position))
            {
                Lamps.Add(null);
            }

            Lamps.Insert(position, lamp);
            return Result.Success();
        }

        public Result RemoveLamp(Guid id)
        {
            bool foundLamp = false; 
            for (int i = 0; i < Lamps.Count; i++)
            {
                if(Lamps[i].Id == id)
                {
                    Lamps.RemoveAt(i);
                    foundLamp = true;
                }
            }

            if (foundLamp == false)
            {
                throw new ArgumentException("not valid id");
            }

            return Result.Success();
        }

        public Result RemoveLamp(string name)
        {
            bool foundLamp = false;
            for (int i = 0; i < Lamps.Count; i++)
            {
                if (Lamps[i].Name == name)
                {
                    Lamps.RemoveAt(i);
                    foundLamp = true;
                }
            }

            if (foundLamp == false)
            {
                throw new ArgumentException("not valid name");
            }

            return Result.Success();
        }

        public Result RemoveInPosition(int position)
        {
            Lamps.RemoveAt(LampValidator.IsInMinMax(position, 0, Lamps.Count - 1));
            return Result.Success();
        }

        public Result SetIntensityForAllLamps(Brightness newBrightness)
        {
            foreach (AbstractLamp lamp in Lamps)
            {
                lamp.SetBrightness(newBrightness);
            }
            return Result.Success();
        }

        public Result SetIntensityForLamp(Guid id, Brightness brightness)
        {
            bool foundLamp = false;
            foreach (AbstractLamp lamp in Lamps)
            {
                if (lamp.Id == id)
                {
                    lamp.SetBrightness(brightness);
                    foundLamp = true;
                }
            }

            if (foundLamp == false)
                throw new ArgumentException("not valid id");
            
            return Result.Success();
        }

        public Result SetIntensityForLamp(string name, Brightness brightness)
        {
            bool foundLamp = false;
            foreach (AbstractLamp lamp in Lamps)
            {
                if (lamp.Name == name)
                {
                    lamp.SetBrightness(brightness);
                    foundLamp = true;
                }
            }

            if (foundLamp == false)
                throw new ArgumentException("not valid id");

            return Result.Success();
        }

        public AbstractLamp? FindLampWithMaxIntensity()
        {
            AbstractLamp? maxLamp;
            if (Lamps.Count == 0)
            {
                maxLamp = null;
            }
            else
            {
                maxLamp = Lamps[0];
                foreach (AbstractLamp lamp in Lamps)
                {
                    if (lamp.Brightness > maxLamp.Brightness)
                    {
                        maxLamp = lamp;
                    }
                }
            }

            return maxLamp;

        }


        public AbstractLamp? FindLampWithMinIntensity()
        {
            AbstractLamp? minLamp;
            if (Lamps.Count == 0)
            {
                minLamp = null;
            } else
            {
                minLamp = Lamps[0];
                foreach (AbstractLamp lamp in Lamps)
                {
                    if (lamp.Brightness < minLamp.Brightness)
                    {
                        minLamp = lamp;
                    }
                }
            }

            return minLamp;
        }

        public AbstractLamp? FindLampById(Guid id)
        {
            AbstractLamp? lampToFind = null;
            bool haveFoundedLamp = false;
            if (Lamps.Count == 0)
            {
                lampToFind = null;
                haveFoundedLamp = true;
            } else
            {
                foreach (AbstractLamp lamp in Lamps)
                {
                    if (lamp.Id == id)
                    {
                        lampToFind = lamp;
                        haveFoundedLamp = true; 
                    }
                }
            }

            if(haveFoundedLamp == false)
            {
                throw new ArgumentException("not valid id");
            }

            return lampToFind;
        }

        public List<AbstractLamp> FindLampsByIntensityRange(int min, int max)
        {
            List<AbstractLamp> lampsInIntensityRange = new List<AbstractLamp>();

            LampValidator.IsInMinMax(min, 0, 100);
            LampValidator.IsInMinMax(max, 0, 100);

            if(min >=  max || max <= min)            
                throw new ArgumentException("value cannot be equal, min cannot be greater than max and max cannot be smaller than min");
            

            foreach (AbstractLamp lamp in Lamps)
            {
                if(lamp.Brightness >= min &&  lamp.Brightness <= max)
                {
                    lampsInIntensityRange.Add(lamp);
                }
            }

            return lampsInIntensityRange;
        }

        public List<AbstractLamp> FindAllOn()
        {
            List<AbstractLamp> lampsOn = new List<AbstractLamp>();
            {
                foreach(AbstractLamp lamp in Lamps)
                {
                    if(lamp.DeviceStatus == DeviceStatus.On)
                    {
                        lampsOn.Add(lamp);
                    }
                }
            }

            return lampsOn;
        }

        public List<AbstractLamp> FindAllOff()
        {
            List<AbstractLamp> lampsOff = new List<AbstractLamp>();
            {
                foreach (AbstractLamp lamp in Lamps)
                {
                    if (lamp.DeviceStatus == DeviceStatus.Off)
                    {
                        lampsOff.Add(lamp);
                    }
                }
            }

            return lampsOff;
        }
    }
}

      

