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

namespace BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Queries.GetAllDoors
{
    public sealed class GetAllDoorsQueryHandler: IRequestHandler<GetAllDoorsQuery, Result<List<DoorDto>>>   
    {
        private readonly IDoorRepository _doorRepository;

        public GetAllDoorsQueryHandler(IDoorRepository doorRepository)
        {
            _doorRepository = doorRepository;
        }

        public Task<Result<List<DoorDto>>> Handle(GetAllDoorsQuery request, CancellationToken cancellationToken)
        {
            var doors = _doorRepository.GetAll();
            if (doors.IsFailure)
                return Task.FromResult(Result.Failure<List<DoorDto>>(doors.Error));

            var dtos = new List<DoorDto>();
            foreach(var door in doors.Value)
            {
                dtos.Add(DoorMapper.ToDto(door));
            }

            return Task.FromResult(Result.Success(dtos));
        }
    }
}
