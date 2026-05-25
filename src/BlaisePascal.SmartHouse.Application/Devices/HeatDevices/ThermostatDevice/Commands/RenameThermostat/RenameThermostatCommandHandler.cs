using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.RenameThermostat
{
    public sealed class RenameThermostatCommandHandler: IRequestHandler<RenameThermostatCommand, Result<Guid>>
    {
        private readonly IThermostatRepository _thermostatRepository;

        public RenameThermostatCommandHandler(IThermostatRepository thermostatRepository)
        {
            _thermostatRepository = thermostatRepository;
        }

        public Task<Result<Guid>> Handle(RenameThermostatCommand request, CancellationToken cancellationToken)
        {
            var thermostat = _thermostatRepository.GetById(request.id);
            if(thermostat.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(thermostat.Error));

            var result = thermostat.Value.Rename(Name.CreateNew(request.name));
            if(result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(thermostat.Value.Id));
        }
    }
}
