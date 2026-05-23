using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.BrightenLamp;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.DimmerLamp
{
    public sealed class DimmerLampCommandHandler : IRequestHandler<DimmerLampCommand, Result<Guid>>
    {
        private readonly ILampRepository _repository;

        public DimmerLampCommandHandler(ILampRepository repository)
        {
            _repository = repository;
        }

        public Task<Result<Guid>> Handle(DimmerLampCommand request, CancellationToken cancellationToken)
        {
            var lamp = _repository.GetById(request.id);
            if (lamp.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(lamp.Error));

            var result = lamp.Value.Dimmer(request.value);

            if (result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(lamp.Value.Id));
        }
    }
}
