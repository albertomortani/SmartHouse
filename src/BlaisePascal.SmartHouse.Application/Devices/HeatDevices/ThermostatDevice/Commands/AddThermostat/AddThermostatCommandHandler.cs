using BlaisePascal.SmartHouse.Application.Devices.HeatDevice.ThermostatDevice.Commands;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevice.ThermostatDevice.Commands.AddThermostat;
using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.AddThermostat
{
    public sealed class AddThermostatCommandHandler: IRequestHandler<AddThermostatCommand, Result<Guid>>
    {
        private readonly IThermostatRepository _thermostatRepository;

        public AddThermostatCommandHandler(IThermostatRepository repository)
        {
            _thermostatRepository = repository;
        }

        public Task<Result<Guid>> Handle(AddThermostatCommand request, CancellationToken cancellationToken)
        {
            var thermostat = new Thermostat(Name.CreateNew(request.name), Temperature.ThermostatCreateNew(request.temperature));

            var result = _thermostatRepository.Add(thermostat);
            if (result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(thermostat.Id));
        }
    }
}
