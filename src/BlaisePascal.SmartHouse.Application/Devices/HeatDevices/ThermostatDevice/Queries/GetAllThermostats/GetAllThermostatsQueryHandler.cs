using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.DeviceMapper;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Queries.GetAllThermostats
{
    public sealed class GetAllThermostatsQueryHandler : IRequestHandler<GetAllThermostatQuery, Result<List<ThermostatDto>>>
    {
        private readonly IThermostatRepository _thermostatRepository;

        public GetAllThermostatsQueryHandler(IThermostatRepository thermostatRepository)
        {
            _thermostatRepository = thermostatRepository;
        }

        public Task<Result<List<ThermostatDto>>> Handle(GetAllThermostatQuery request, CancellationToken cancellationToken)
        {
            var thermostats = _thermostatRepository.GetAll();
            if(thermostats.IsFailure)
                return Task.FromResult(Result.Failure<List<ThermostatDto>>(thermostats.Error));

            List<ThermostatDto> dtos = new();
            foreach(var thermostat in thermostats.Value)
            {
                dtos.Add(ThermostatMapper.ToDto(thermostat));
            }

            return Task.FromResult(Result.Success(dtos));
        }
    }
}
