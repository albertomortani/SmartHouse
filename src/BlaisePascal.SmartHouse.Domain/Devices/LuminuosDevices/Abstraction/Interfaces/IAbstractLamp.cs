using BlaisePascal.SmartHouse.Domain.Devices.Abstraction;
using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Domain.Devices.Illumination.Abstraction
{
    public interface IAbstractLamp: IDevice
    {
        Result Brighten(int value);
        Result Dimmer(int value);
        Result SetBrightness(Brightness brightness);
    }
}
