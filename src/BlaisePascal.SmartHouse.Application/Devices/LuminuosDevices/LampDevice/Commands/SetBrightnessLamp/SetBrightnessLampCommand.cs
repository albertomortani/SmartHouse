using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Abstraction;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;

namespace BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.SetBrightnessLamp
{
    public sealed record SetBrightnessLampCommand(Guid id, int value) : IRequest<Result<Guid>>;
}
