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
    public sealed record GetAllThermostatQuery: IRequest<Result<List<ThermostatDto>>>;
}
