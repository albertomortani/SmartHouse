using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.ValueObjects;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.AddAirConditioner
{
    public sealed class AddAirConditionerCommandHandler : IRequestHandler<AddAirConditionerCommand, Result<Guid>>
    {
        private readonly IAirConditionerRepository _airConditionerRepository;

        public AddAirConditionerCommandHandler(IAirConditionerRepository airConditionerRepository)
        {
            _airConditionerRepository = airConditionerRepository;
        }

        public Task<Result<Guid>> Handle(AddAirConditionerCommand request, CancellationToken cancellationToken)
        {
            var airConditioner = new AirConditioner(Name.CreateNew(request.name), Temperature.AirConditionerCreateNew(request.temperature));

            var result = _airConditionerRepository.Add(airConditioner);
            if(result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(airConditioner.Id));
        }
    }
}
