using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.SwitchOffAirConditioner
{
    public sealed record SwitchOnAirConditionerCommand(Guid id): IRequest<Result<Guid>>;
}
