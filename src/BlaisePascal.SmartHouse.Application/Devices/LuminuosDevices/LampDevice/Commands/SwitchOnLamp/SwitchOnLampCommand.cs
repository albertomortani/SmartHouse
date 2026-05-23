using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.SwitchOnLamp
{
    public sealed record SwitchOnLampCommand(Guid id): IRequest<Result<Guid>>;
}
