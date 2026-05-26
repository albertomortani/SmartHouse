using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.CCTV;
using BlaisePascal.SmartHouse.Domain.Devices.CCTV.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;

namespace BlaisePascal.SmartHouse.Application.Commands.Devices.CCTVDevice.AddCCTV
{
    public sealed class AddCCTVCommandHandler : IRequestHandler<AddCCTVCommand, Result<Guid>>
    {
        private readonly ICCTVRepository _repository;

        public AddCCTVCommandHandler(ICCTVRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<Guid>> Handle(AddCCTVCommand request, CancellationToken cancellationToken)
        {
            var name = Name.CreateNew(request.Name);
            var cctv = new CCTV(name);

            var result = _repository.Add(cctv);
            if (result.IsFailure)
            {
                return Result.Failure<Guid>(result.Error);
            }

            return Result.Success(cctv.Id);
        }
    }
}

