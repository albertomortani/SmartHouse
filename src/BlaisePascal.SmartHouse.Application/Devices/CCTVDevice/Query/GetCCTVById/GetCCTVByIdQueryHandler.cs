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

namespace BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.Query.GetCCTVById
{
    public sealed class GetCCTVByIdQueryHandler: IRequestHandler<GetCCTVByIdQuery, Result<CCTVDto>>
    {
        private readonly ICCTVRepository _cctvRepository;
        public GetCCTVByIdQueryHandler(ICCTVRepository cctvRepository)
        {
            _cctvRepository = cctvRepository;
        }

        public Task<Result<CCTVDto>> Handle(GetCCTVByIdQuery request, CancellationToken cancellationToken)
        {
            var cctv = _cctvRepository.GetById(request.id);
            if(cctv.IsFailure)
                return Task.FromResult(Result.Failure<CCTVDto>(cctv.Error));

            return Task.FromResult(Result.Success(CCTVMapper.ToDto(cctv.Value)));
        }
    }
}
