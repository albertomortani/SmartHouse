using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat.ValueObjects;
using BlaisePascal.SmartHouse.SharedKernel;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.DecreaseTemperatureThermostat
{
    public sealed class DecreaseTemperatureThermostatHandler
    {
        private readonly IThermostatRepository _thermostatRepository;

        public DecreaseTemperatureThermostatHandler(IThermostatRepository thermostatRepository)
        {
            _thermostatRepository = thermostatRepository;
        }

        public Task<Result<Guid>> Handle(DecreaseTemperatureThermostatCommand request, CancellationToken cancellationToken)
        {
            var thermostat = _thermostatRepository.GetById(request.id);
            if (thermostat.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(thermostat.Error));

            var result = thermostat.Value.DecreaseTemperature(request.value);
            if (result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(thermostat.Value.Id));
        }
    }
}