using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevice.ThermostatDevice.Commands.RemoveThermostat
{
    public sealed record RemoveThermostatCommand(Guid id): IRequest<Result<Guid>>;
}
