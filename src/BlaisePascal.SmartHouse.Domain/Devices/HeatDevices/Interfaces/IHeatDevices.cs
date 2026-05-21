using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.ValueObjects;
using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Domain.Devices.HeatDevices
{
    public interface IHeatDevices
    {
        Result SetTemperature(Temperature temperature);
        Result SetTemperature();
        Result IncreaseTemperature();
        Result IncreaseTemperature(int value);
        Result DecreaseTemperature();
        Result DecreaseTemperature(int value);
    }
}
