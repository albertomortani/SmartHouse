using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.IncreaseTemperatureAirConditioner
{
    public sealed class IncreaseTemperatureAirConditionerHandler : IRequestHandler<IncreaseTemperatureAirConditionerCommand, Result<Guid>>
    {
        private readonly IAirConditionerRepository _airConditionerRepository;

        public IncreaseTemperatureAirConditionerHandler(IAirConditionerRepository repository)
        {
            _airConditionerRepository = repository;
        }
        public Task<Result<Guid>> Handle(IncreaseTemperatureAirConditionerCommand request, CancellationToken cancellationToken)
        {
            var airConditioner = _airConditionerRepository.GetById(request.id);
            if (airConditioner.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(airConditioner.Error));

            var result = airConditioner.Value.IncreaseTemperature(request.value);
            if(result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(airConditioner.Value.Id));
        }
    }
}
