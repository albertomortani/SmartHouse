using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.RemoveLamp
{
    public sealed class RemoveLampCommandHandler: IRequestHandler<RemoveLampCommand, Result<Guid>>
    {
        private readonly ILampRepository _lampRepository;

        public RemoveLampCommandHandler(ILampRepository lampRepository)
        {
            _lampRepository = lampRepository;
        }

        public Task<Result<Guid>> Handle(RemoveLampCommand request, CancellationToken cancellationToken)
        {
            var result = _lampRepository.Remove(request.id);

            if (result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(request.id));
        }
    }
}
