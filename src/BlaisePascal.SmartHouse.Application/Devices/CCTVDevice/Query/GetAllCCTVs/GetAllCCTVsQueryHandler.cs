using BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.DeviceMapper;
using BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.CCTV.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.Query.GetAllCCTVs
{
    public sealed class GetAllCCTVsQueryHandler : IRequestHandler<GetAllCCTVsQuery, Result<List<CCTVDto>>>
    {
        private readonly ICCTVRepository _cctvRepository;

        public GetAllCCTVsQueryHandler(ICCTVRepository cctvRepository)
        {
            _cctvRepository = cctvRepository;
        }
        public Task<Result<List<CCTVDto>>> Handle(GetAllCCTVsQuery request, CancellationToken cancellationToken)
        {
            var cctvs = _cctvRepository.GetAll();
            if(cctvs.IsFailure)
                return Task.FromResult(Result.Failure<List<CCTVDto>>(cctvs.Error));

            List<CCTVDto> dtos = new();
            foreach(var cctv in cctvs.Value)
            {
                dtos.Add(CCTVMapper.ToDto(cctv));
            }

            return Task.FromResult(Result.Success(dtos));
        }
    }
}
