using BlaisePascal.SmartHouse.Application.Devices.Luminuos.Lamps.Queries;
using BlaisePascal.SmartHouse.Application.Devices.Luminuos.Lamps.Queries.GetAllLamps;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.DeviceMapper;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.Lamps.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.LuminuosDevices;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Queries.GetAllLamps
{
    public sealed class GetAllLampsQueryHandler : IRequestHandler<GetAllLampsQuery, Result<List<LampDto>>>
    {
        private readonly ILampRepository _lampRepository;
        public GetAllLampsQueryHandler(ILampRepository repository)
        {
            _lampRepository = repository;
        }

        public Task<Result<List<LampDto>>> Handle(GetAllLampsQuery request, CancellationToken cancellationToken)
        {
            var lamps = _lampRepository.GetAll();
            if (lamps.IsFailure)
            {
                return Task.FromResult(Result.Failure<List<LampDto>>(lamps.Error));
            }

            List<LampDto> lampDtos = new();
            foreach (var item in lamps.Value)
            {
                lampDtos.Add(LampMapper.ToDto(item));
            }

            return Task.FromResult(Result.Success(lampDtos));
        }
    }
}
