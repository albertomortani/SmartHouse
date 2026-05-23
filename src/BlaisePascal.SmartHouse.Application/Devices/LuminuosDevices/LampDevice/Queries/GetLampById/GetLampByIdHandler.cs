using BlaisePascal.SmartHouse.Application.Devices.Luminuos.Lamps.Queries;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.DeviceMapper;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.Lamps.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Queries.GetLampById
{
    public sealed class GetLampByIdQueryHandler : IRequestHandler<GetLampByIdQuery, Result<LampDto>>
    {
        private readonly ILampRepository _lampRepository;

        public GetLampByIdQueryHandler(ILampRepository repository)
        {
            _lampRepository = repository;
        }       

        public Task<Result<LampDto>> Handle(GetLampByIdQuery request, CancellationToken cancellationToken)
        {
            var lamp = _lampRepository.GetById(request.Id);
            if(lamp.IsFailure)
            {
                return Task.FromResult(Result.Failure<LampDto>(lamp.Error));
            }

            return Task.FromResult(Result.Success(LampMapper.ToDto(lamp.Value)));
        }
    }
}
