using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.CCTV.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.CCTV.ValueObjects;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.Commands.SetZoom
{
    public sealed class SetZoomCommandHandler : IRequestHandler<SetZoomCommand, Result<Guid>>
    {
        private readonly ICCTVRepository _cctvRepository;

        public SetZoomCommandHandler(ICCTVRepository cctvRepository)
        {
            _cctvRepository = cctvRepository;
        }

        public Task<Result<Guid>> Handle(SetZoomCommand request, CancellationToken cancellationToken)
        {
            var cctv = _cctvRepository.GetById(request.id);
            if (cctv.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(cctv.Error));

            var result = cctv.Value.SetZoom(Zoom.CreateNew(request.value));
            if (result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(cctv.Value.Id));
        }
    }
}
