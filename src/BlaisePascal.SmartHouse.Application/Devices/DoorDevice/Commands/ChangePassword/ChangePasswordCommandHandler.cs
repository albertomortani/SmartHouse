using BlaisePascal.SmartHouse.Domain.Devices.Door.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.Door.ValueObjects;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Commands.ChangePassword
{
    public sealed class ChangePasswordCommandHandler: IRequestHandler<ChangePasswordCommand, Result<Guid>>  
    {
        private readonly IDoorRepository _doorRepository;

        public ChangePasswordCommandHandler(IDoorRepository doorRepository)
        {
            _doorRepository = doorRepository;
        }

        public Task<Result<Guid>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            var door = _doorRepository.GetById(request.id);

            if(door.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(door.Error));   

            var result = door.Value.ChangePassword(Password.CreateNew(request.oldPassword), Password.CreateNew(request.newPassword));
            if(result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(door.Value.Id));
        }
    }
}
