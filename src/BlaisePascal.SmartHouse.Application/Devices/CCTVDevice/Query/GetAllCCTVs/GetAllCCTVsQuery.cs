using BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.Dto;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.Query.GetAllCCTVs
{
    public sealed record GetAllCCTVsQuery: IRequest<Result<List<CCTVDto>>>;
}
