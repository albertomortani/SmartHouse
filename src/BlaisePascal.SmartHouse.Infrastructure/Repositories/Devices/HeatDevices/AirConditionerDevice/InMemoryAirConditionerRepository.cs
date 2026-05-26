using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Infrastructure.Repositories.Devices.HeatDevices.AirConditionerDevice
{
    public class InMemoryAirConditionerRepository : IAirConditionerRepository
    {
        private readonly List<AirConditioner> _airConditioners;

        public InMemoryAirConditionerRepository()
        {
            _airConditioners = new List<AirConditioner>
            {
                new AirConditioner(Name.CreateNew("air 1")),
                new AirConditioner(Name.CreateNew("air 2")),
                new AirConditioner(Name.CreateNew("air 3"))
            };
        }

        public Result<List<AirConditioner>> GetAll()
        {
            if (_airConditioners.Count == 0)
                return Result.Failure<List<AirConditioner>>(new Error("InMemoryAirConditionerRepository.GetAll", "No air conditioners in repository", ErrorType.NotFound));

            return _airConditioners;
        }

        public Result<AirConditioner> GetById(Guid id)
        {
            foreach (var airConditioner in _airConditioners)
            {
                if (airConditioner.Id == id)
                {
                    return Result.Success(airConditioner);
                }
            }

            return Result.Failure<AirConditioner>(new Error("InMemoryAirConditionerRepository.GetById", "Air conditioner not found", ErrorType.NotFound));
        }

        public Result Add(AirConditioner airConditioner)
        {
            if (airConditioner == null)
            {
                return Result.Failure(new Error("InMemoryAirConditionerRepository.Add", "Air conditioner cannot be null", ErrorType.Problem));
            }

            _airConditioners.Add(airConditioner);
            return Result.Success();
        }

        public Result Remove(Guid id)
        {
            var airConditionerResult = GetById(id);
            if (airConditionerResult.IsFailure)
            {
                return Result.Failure(airConditionerResult.Error);
            }

            _airConditioners.Remove(airConditionerResult.Value);
            return Result.Success();
        }

        public Result Update(AirConditioner airConditioner)
        {
            if (airConditioner == null)
                return Result.Failure(new Error("InMemoryAirConditionerRepository.Update", "Air conditioner cannot be null", ErrorType.Problem));

            return Result.Success();
        }
    }
}