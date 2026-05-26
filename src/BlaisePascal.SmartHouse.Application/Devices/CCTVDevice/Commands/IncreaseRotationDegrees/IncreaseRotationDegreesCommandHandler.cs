using BlaisePascal.SmartHouse.Domain.Devices.CCTV.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.Commands.IncreaseRotationDegrees
{
    public sealed class IncreaseRotationDegreesCommandHandler : IRequestHandler<IncreaseRotationDegreesCommand, Result<Guid>>
    {

        private readonly ICCTVRepository _cctvRepository;

        public IncreaseRotationDegreesCommandHandler(ICCTVRepository cctvRepository)
        {
            _cctvRepository = cctvRepository;
        }

        public Task<Result<Guid>> Handle(IncreaseRotationDegreesCommand request, CancellationToken cancellationToken)
        {
            var cctv = _cctvRepository.GetById(request.id);
            if (cctv.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(cctv.Error));

            var result = cctv.Value.IncreaseRotationDegrees(request.value);
            if (result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(cctv.Value.Id));
        }
    }
    }
}
