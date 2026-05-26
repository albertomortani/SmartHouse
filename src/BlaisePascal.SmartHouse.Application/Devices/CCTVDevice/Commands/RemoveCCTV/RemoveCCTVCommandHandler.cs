using BlaisePascal.SmartHouse.Domain.Devices.CCTV.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.Commands.RemoveCCTV
{
    public sealed class RemoveCCTVCommandHandler : IRequestHandler<RemoveCCTVCommand, Result<Guid>>
    {
        private readonly ICCTVRepository _cctvRepository;
        public RemoveCCTVCommandHandler(ICCTVRepository cctvRepository)
        {
            _cctvRepository = cctvRepository;
        }
        public Task<Result<Guid>> Handle(RemoveCCTVCommand request, CancellationToken cancellationToken)
        {
            var result = _cctvRepository.Remove(request.id);
            if(result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(request.id));
        }
    }
}
