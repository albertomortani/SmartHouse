using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.Interfaces;
using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Domain.Devices.Abstraction
{
    public interface IDevice: ISwitchable
    {
        Result Rename(Name name);
    }
}
