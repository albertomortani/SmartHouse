using BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.Dto;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.Query.GetCCTVById
{
    public sealed record GetCCTVByIdQuery(Guid id): IRequest<Result<CCTVDto>>;
}
