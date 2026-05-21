using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner;
using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.Repositories
{
    public interface IAirConditionerRepository
    {
        Result Add(AirConditioner airConditioner);
        Result Update(AirConditioner airConditioner);
        Result Remove(Guid id);
        AirConditioner GetById(Guid id);
        List<AirConditioner> GetAll();
    }
}
