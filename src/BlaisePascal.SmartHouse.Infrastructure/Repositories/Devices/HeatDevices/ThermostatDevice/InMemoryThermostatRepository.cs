using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Infrastructure.Repositories.Devices.HeatDevices.ThermostatDevice
{
    public class InMemoryThermostatRepository: IThermostatRepository
    {
        private readonly List<Thermostat> _thermostats;

        public InMemoryThermostatRepository()
        {
            _thermostats = new List<Thermostat>();
            {
                new Thermostat(Name.CreateNew("Thermostat 1"));
                new Thermostat(Name.CreateNew("Thermostat 2"));
                new Thermostat(Name.CreateNew("Thermostat 3"));
            }
        }

        public Result<List<Thermostat>> GetAll()
        {
            if(_thermostats.Count == 0) 
                return Result.Failure<List<Thermostat>>(new Error("InMemoryThermostatRepository.GetAll", "No thermostats in repository", ErrorType.NotFound));
            return _thermostats;
        }

        public Result<Thermostat> GetById(Guid id)
        {
            foreach (var thermostat in _thermostats)
            {
                if (thermostat.Id == id)
                {
                    return Result.Success(thermostat);
                }
            }

            return Result.Failure<Thermostat>(new Error ("InMemoryThermostatRepository.GetById", "Thermostat not found", ErrorType.NotFound));
        }

        public Result Add(Thermostat thermostat)
        {
            if (thermostat == null)
            {
                Result.Failure(new Error("InMemoryThermostatRepository.Add", "Thermostat cannot be null", ErrorType.Problem));
            }
            _thermostats.Add(thermostat);
            return Result.Success();
        }

        public Result Remove(Guid id)
        {
            var thermostat = GetById(id);
            if (thermostat .IsFailure)
            {
                Result.Failure(thermostat.Error);

            }

            _thermostats.Remove(thermostat.Value);
            return Result.Success();
        }

        public Result Update(Thermostat thermostat)
        {
            if(thermostat == null)
                return Result.Failure(new Error("InMemoryThermostatRepository.Update", "Thermostat cannot be null", ErrorType.Problem));

            return Result.Success();
        }
    }
}
