using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.Commands.RenameCCTV
{
    public sealed record RenameCCTVCommand(Guid id, string name): IRequest<Result<Guid>>;
}
