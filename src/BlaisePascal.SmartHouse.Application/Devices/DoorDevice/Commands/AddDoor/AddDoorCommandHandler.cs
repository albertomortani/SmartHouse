using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.Door;
using BlaisePascal.SmartHouse.Domain.Devices.Door.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.Door.ValueObjects;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Commands.AddDoor
{
    public sealed class AddDoorCommandHandler : IRequestHandler<AddDoorCommand, Result<Guid>>
    {
        private readonly IDoorRepository _doorRepository;

        public AddDoorCommandHandler(IDoorRepository doorRepository)
        {
            _doorRepository = doorRepository;
        }


        public Task<Result<Guid>> Handle(AddDoorCommand request, CancellationToken cancellationToken)
        {
            var door = new Door(Name.CreateNew(request.name), Password.CreateNew(request.password));

            var result = _doorRepository.Add(door);
            if(result.IsFailure)
            {
                return Task.FromResult(Result.Failure<Guid>(result.Error));
            }

            return Task.FromResult(Result.Success(door.Id));
        }
    }
}
