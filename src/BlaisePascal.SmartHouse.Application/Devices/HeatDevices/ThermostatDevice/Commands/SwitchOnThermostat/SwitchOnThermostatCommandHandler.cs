using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.SwitchOffAirConditioner;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.SwitcOnThermostat;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using Microsoft.IdentityModel.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.SwitchOnThermostat
{
    public sealed class SwitchOnThermostatCommandHandler : IRequestHandler<SwitchOnThermostatCommand, Result<Guid>>
    {
        private readonly IThermostatRepository _thermostatRepository;
        public SwitchOnThermostatCommandHandler(IThermostatRepository repository)
        {
            _thermostatRepository = repository;
        }

        public Task<Result<Guid>> Handle(SwitchOnThermostatCommand request, CancellationToken cancellationToken)
        {
            var t = _thermostatRepository.GetById(request.id);
            if (t.IsFailure)

                return Task.FromResult(Result.Failure<Guid>(t.Error));
            var result = t.Value.SwitchOn();

            if (result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(t.Value.Id));
        }
    }
}
