using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.SetDefaultTemperatureAirConditioner
{
    public sealed class SetDefaultTemperatureAirConditionerHandler : IRequestHandler<SetDefaultTemperatureAirConditionerCommand, Result<Guid>>
    {
        private readonly IAirConditionerRepository _airConditionerRepository;

        public SetDefaultTemperatureAirConditionerHandler(IAirConditionerRepository repository)
        {
            _airConditionerRepository = repository;
        }
        public Task<Result<Guid>> Handle(SetDefaultTemperatureAirConditionerCommand request, CancellationToken cancellationToken)
        {
            var airConditioner = _airConditionerRepository.GetById(request.id);
            if (airConditioner.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(airConditioner.Error));

            var result = airConditioner.Value.SetTemperature();
            if (result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(airConditioner.Value.Id));
        }
    }
}
