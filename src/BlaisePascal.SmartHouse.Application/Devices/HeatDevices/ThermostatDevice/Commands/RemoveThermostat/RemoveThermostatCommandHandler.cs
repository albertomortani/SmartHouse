using BlaisePascal.SmartHouse.Application.Devices.HeatDevice.ThermostatDevice.Commands;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevice.ThermostatDevice.Commands.RemoveThermostat;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.RemoveThermostat
{
    public sealed class RemoveThermostatCommandHandler: IRequestHandler<RemoveThermostatCommand, Result<Guid>>
    {
        private readonly IThermostatRepository _thermostatRepository;

        public RemoveThermostatCommandHandler(IThermostatRepository repository)
        {
            _thermostatRepository = repository;
        }

        public Task<Result<Guid>> Handle(RemoveThermostatCommand request, CancellationToken cancellationToken)
        {
            var thermostat = _thermostatRepository.GetById(request.id);
            if(thermostat.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(thermostat.Error));

            var result = _thermostatRepository.Remove(thermostat.Value.Id);
            if(result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success<Guid>(thermostat.Value.Id));
        }
    }
}
