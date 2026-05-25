using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Commands.RenameThermostat
{
    public sealed record RenameThermostatCommand(Guid id, string name): IRequest<Result<Guid>>;
}
