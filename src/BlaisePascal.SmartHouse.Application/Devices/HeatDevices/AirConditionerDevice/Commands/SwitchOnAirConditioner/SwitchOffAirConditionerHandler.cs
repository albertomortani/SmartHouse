using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.SwitchOffAirConditioner;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.SwitchOnAirConditioner
{
    public sealed class SwitchOffAirConditionerHandler : IRequestHandler<SwitchOffAirConditionerCommand, Result<Guid>>
    {
        private readonly IAirConditionerRepository _airConditionerRepository;
        public SwitchOffAirConditionerHandler(IAirConditionerRepository repository)
        {
            _airConditionerRepository = repository;
        }

        public Task<Result<Guid>> Handle(SwitchOffAirConditionerCommand request, CancellationToken cancellationToken)
        {
            var air = _airConditionerRepository.GetById(request.id);
            if (air.IsFailure)

                return Task.FromResult(Result.Failure<Guid>(air.Error));
            var result = air.Value.SwitchOff();

            if (result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(air.Value.Id));
        }
    }
}
