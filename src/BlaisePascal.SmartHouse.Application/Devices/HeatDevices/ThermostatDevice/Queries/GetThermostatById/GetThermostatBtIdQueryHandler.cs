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

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Queries.GetThermostatById
{
    public sealed class GetThermostatByIdQueryHandler : IRequestHandler<GetThermostatByIdQuery, Result<ThermostatDto>>
    {
        private readonly IThermostatRepository _thermostatRepository;

        public GetThermostatByIdQueryHandler(IThermostatRepository thermostatRepository)
        {
            _thermostatRepository = thermostatRepository;
        }

        public Task<Result<ThermostatDto>> Handle(GetThermostatByIdQuery request, CancellationToken cancellationToken)
        {
            var thermostat = _thermostatRepository.GetById(request.id);
            if(thermostat.IsFailure)
                return Task.FromResult(Result.Failure<ThermostatDto>(thermostat.Error));

            return Task.FromResult(Result.Success(ThermostatMapper.ToDto(thermostat.Value)));
        }
    }
}
