using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Abstraction;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.LuminuosDevices;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;

namespace BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.AddLamp
{
    public sealed class AddLampCommandHandler : IRequestHandler<AddLampCommand, Result<Guid>>
    {
        private readonly ILampRepository _repository;

        public AddLampCommandHandler(ILampRepository repository)
        {
            _repository = repository;
        }

        public Task<Result<Guid>> Handle(AddLampCommand request, CancellationToken cancellationToken)
        {
            var lamp = new Lamp(Brightness.CreateNew(request.value), Name.CreateNew(request.name));

            var result = _repository.Add(lamp);

            if(result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(lamp.Id));
        }
    }
}
