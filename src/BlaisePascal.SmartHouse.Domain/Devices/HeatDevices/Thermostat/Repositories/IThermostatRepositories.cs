using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat.Repositories
{
    public interface IThermostatRepositories
    {
        Result Add(Thermostat thermostat);
        Result Remove(Guid id);
        Result Update(Thermostat thermostat);
        Thermostat GetById(Guid id);
        List<Thermostat> GetAll();
    }
}
