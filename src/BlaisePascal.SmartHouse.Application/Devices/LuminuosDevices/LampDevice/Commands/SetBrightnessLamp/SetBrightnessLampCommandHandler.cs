using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Abstraction;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.SetBrightnessLamp
{
    public sealed class SetBrightnessLampCommandHandler : IRequestHandler<SetBrightnessLampCommand, Result<Guid>>
    {
        private readonly ILampRepository _lampRepository;

        public SetBrightnessLampCommandHandler(ILampRepository lampRepository)
        {
            _lampRepository = lampRepository;
        }
        public Task<Result<Guid>> Handle(SetBrightnessLampCommand request, CancellationToken cancellationToken)
        {
            var lamp = _lampRepository.GetById(request.id);
            if (lamp.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(lamp.Error));
            
            var result = lamp.Value.SetBrightness(Brightness.CreateNewNormal(request.value));
            if (result.IsFailure)
                return Task.FromResult(Result.Failure<Guid>(result.Error));

            return Task.FromResult(Result.Success(lamp.Value.Id));                
        }
    }
}
