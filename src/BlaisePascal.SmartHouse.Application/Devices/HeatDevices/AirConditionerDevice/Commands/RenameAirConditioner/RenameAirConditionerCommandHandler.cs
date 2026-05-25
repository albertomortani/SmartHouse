using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.RenameAirConditioner
{
    public sealed class RenameAirConditionerCommandHandler : IRequestHandler<RenameAirConditionerCommand, Result<Guid>>
    {
        private readonly IAirConditionerRepository _airConditionerRepository;

        public RenameAirConditionerCommandHandler(IAirConditionerRepository airConditionerRepository)
        {
            _airConditionerRepository = airConditionerRepository;
        }
        public Task<Result<Guid>> Handle(RenameAirConditionerCommand request, CancellationToken cancellationToken)
        {
            var airConditioner = _airConditionerRepository.GetById(request.id);
            if(airConditioner.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(airConditioner.Error));

            var result = airConditioner.Value.Rename(Name.CreateNew(request.name));
            if(result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error)); 

            return Task.FromResult(Result.Success(airConditioner.Value.Id));
        }
    }
}
