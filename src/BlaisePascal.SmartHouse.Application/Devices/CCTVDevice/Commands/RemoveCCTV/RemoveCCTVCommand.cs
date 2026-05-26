using BlaisePascal.SmartHouse.Domain.Devices.CCTV.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;

namespace BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.Commands.RemoveCCTV
{
    public sealed record RemoveCCTVCommand(Guid id): IRequest<Result<Guid>>;
}
