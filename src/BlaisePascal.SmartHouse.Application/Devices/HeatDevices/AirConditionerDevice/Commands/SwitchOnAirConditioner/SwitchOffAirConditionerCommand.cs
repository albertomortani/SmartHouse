using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.SwitchOnAirConditioner
{
    public sealed record SwitchOffAirConditionerCommand(Guid id): IRequest<Result<Guid>>;
}
