using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat.Repositories
{
    public interface IThermostatRepository
    {
        Result Add(Thermostat thermostat);
        Result Remove(Guid id);
        Result Update(Thermostat thermostat);
        Result<Thermostat> GetById(Guid id);
        Result<List<Thermostat>> GetAll();
    }
}
