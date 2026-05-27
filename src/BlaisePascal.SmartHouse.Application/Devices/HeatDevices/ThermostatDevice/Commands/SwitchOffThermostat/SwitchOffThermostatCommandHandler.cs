using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.SwitcOnThermostat;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.SwitchOffThermostat
{
    public sealed class SwitchOffThermostatCommandHandler: IRequestHandler<SwitchOffThermostatCommand, Result<Guid>>
    {
        private readonly IThermostatRepository _thermostatRepository;
        public SwitchOffThermostatCommandHandler(IThermostatRepository repository)
        {
            _thermostatRepository = repository;
        }

        public Task<Result<Guid>> Handle(SwitchOffThermostatCommand request, CancellationToken cancellationToken)
        {
            var t = _thermostatRepository.GetById(request.id);
            if (t.IsFailure)

                return Task.FromResult(Result.Failure<Guid>(t.Error));
            var result = t.Value.SwitchOff();

            if (result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(t.Value.Id));
        }
        }
}
