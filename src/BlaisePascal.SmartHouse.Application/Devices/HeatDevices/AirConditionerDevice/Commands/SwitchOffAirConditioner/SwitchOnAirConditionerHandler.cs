using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.SwitchOffAirConditioner
{
    public sealed class SwitchOnAirConditionerHandler: IRequestHandler<SwitchOnAirConditionerCommand, Result<Guid>>
    {
        private readonly IAirConditionerRepository _airConditionerRepository;
        public SwitchOnAirConditionerHandler(IAirConditionerRepository repository)
        {
            _airConditionerRepository = repository;
        }

        public Task<Result<Guid>> Handle(SwitchOnAirConditionerCommand request, CancellationToken cancellationToken)
        {
            var air = _airConditionerRepository.GetById(request.id);
            if (air.IsFailure)

                return Task.FromResult(Result.Failure<Guid>(air.Error));
            var result = air.Value.SwitchOn();

            if (result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(air.Value.Id));
        }
    }
}
