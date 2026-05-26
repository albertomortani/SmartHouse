using BlaisePascal.SmartHouse.Domain.Devices.CCTV.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.CCTV.ValueObjects;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.Commands.DecreaseRotationDegrees
{
    public sealed class DecreaseRotationDegreesCommandHandler: IRequestHandler<DecreaseRotationDegreesCommand, Result<Guid>>
    {
        private readonly ICCTVRepository _cCTVRepository;

        public DecreaseRotationDegreesCommandHandler(ICCTVRepository cCTVRepository)
        {
            _cCTVRepository = cCTVRepository;
        }

        public Task<Result<Guid>> Handle(DecreaseRotationDegreesCommand request, CancellationToken cancellationToken)
        {
            var cctv = _cCTVRepository.GetById(request.id);
            if (cctv.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(cctv.Error));

            var result = cctv.Value.DecreaseRotationDegrees(request.value);
            if(result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(cctv.Value.Id));
        }
    }
}
