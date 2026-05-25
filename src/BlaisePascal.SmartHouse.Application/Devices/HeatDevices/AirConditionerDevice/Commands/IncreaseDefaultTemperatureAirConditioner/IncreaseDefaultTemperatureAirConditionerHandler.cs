using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.ValueObjects;
using BlaisePascal.SmartHouse.SharedKernel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.IncreaseDefaultTemperatureAirConditioner
{
    public sealed class IncreaseDefaultTemperatureAirConditionerHandler
    {
        private readonly IAirConditionerRepository _airConditionerRepository;

        public IncreaseDefaultTemperatureAirConditionerHandler(IAirConditionerRepository airConditionerRepository)
        {
            _airConditionerRepository = airConditionerRepository;
        }

        public Task<Result<Guid>> Handle(IncreaseDefaultTemperatureAirConditionerCommand request, CancellationToken cancellationToken)
        {
            var airConditioner = _airConditionerRepository.GetById(request.id);
            if (airConditioner.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(airConditioner.Error));

            var result = airConditioner.Value.IncreaseTemperature();
            if(result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(airConditioner.Value.Id));
        }
    }
}
