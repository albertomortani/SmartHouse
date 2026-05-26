using BlaisePascal.SmartHouse.Domain.Devices.CCTV.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.Commands.DecreaseZoom
{
    public sealed class DecreaseZoomCommandHandler : IRequestHandler<DecreaseZoomCommand, Result<Guid>>
    {
        private readonly ICCTVRepository _cctvRTepository;

        public DecreaseZoomCommandHandler(ICCTVRepository repository)
        {
            _cctvRTepository = repository;
        }
        public Task<Result<Guid>> Handle(DecreaseZoomCommand request, CancellationToken cancellationToken)
        {
            var cctv = _cctvRTepository.GetById(request.id);
            if (cctv.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(cctv.Error));

            var result = cctv.Value.DecreaseZoom(request.value);
            if (result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(cctv.Value.Id));
        }
    }
    }
}
