using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Commands.UnlockDoor;
using BlaisePascal.SmartHouse.Domain.Devices.Door.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.Door.ValueObjects;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Commands.UnLockDoor
{
    public sealed class UnLockDoorCommandHandler: IRequestHandler<UnLockDoorCommand, Result<Guid>>
    {
        private readonly IDoorRepository _doorRepository;

        public UnLockDoorCommandHandler(IDoorRepository doorRepository)
        {
            _doorRepository = doorRepository;
        }

        public Task<Result<Guid>> Handle(UnLockDoorCommand request, CancellationToken cancellationToken)
        {
            var door = _doorRepository.GetById(request.id);
            if (door.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(door.Error));

            var result = door.Value.Unlock(Password.CreateNew(request.password));
            if (result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(door.Value.Id));
        }
    }
}
