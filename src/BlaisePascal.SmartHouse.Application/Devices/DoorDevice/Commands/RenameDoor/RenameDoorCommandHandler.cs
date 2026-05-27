using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.Door.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Commands.RenameDoor
{
    public sealed class RenameDoorCommandHandler: IRequestHandler<RenameDoorCommand, Result<Guid>>
    {
        private readonly IDoorRepository _doorRepository;

        public RenameDoorCommandHandler(IDoorRepository doorRepository)
        {
            _doorRepository = doorRepository;
        }

        public Task<Result<Guid>> Handle(RenameDoorCommand request, CancellationToken cancellationToken)
        {
            var door = _doorRepository.GetById(request.id);
            if (door.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(door.Error));

            var result = door.Value.Rename(Name.CreateNew(request.name));
            if (result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(door.Value.Id));
        }
    }
}
