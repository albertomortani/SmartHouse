using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.DeviceMapper;
using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.Door.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Queries.GetDoorById
{
    public sealed class GetDoorByIdQueryHandler: IRequestHandler<GetDoorByIdQuery, Result<DoorDto>>
    {
        private readonly IDoorRepository _doorRepository;

        public GetDoorByIdQueryHandler(IDoorRepository doorRepository)
        {
            _doorRepository = doorRepository;
        }

        public Task<Result<DoorDto>> Handle(GetDoorByIdQuery request, CancellationToken cancellationToken)
        {
            var door = _doorRepository.GetById(request.id);
            if(door.IsFailure)
                return Task.FromResult(Result.Failure<DoorDto>(door.Error));

            return Task.FromResult(Result.Success(DoorMapper.ToDto(door.Value)));
        }
    }
}
