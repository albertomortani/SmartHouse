using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.DecreaseDefaultTemperatureThermostat
{
    public sealed class DecreaseDefaultTemperatureThermostatHandler
    {
        private readonly IThermostatRepository _thermostatRepository;

        public DecreaseDefaultTemperatureThermostatHandler(IThermostatRepository thermostatRepository)
        {
            _thermostatRepository = thermostatRepository;
        }

        public Task<Result<Guid>> Handle(DecreaseDefaultTemperatureThermostatCommand request, CancellationToken cancellationToken)
        {
            var thermostat = _thermostatRepository.GetById(request.id);
            if (thermostat.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(thermostat.Error));

            var result = thermostat.Value.DecreaseTemperature();
            if (result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(thermostat.Value.Id));
        }
    }
}