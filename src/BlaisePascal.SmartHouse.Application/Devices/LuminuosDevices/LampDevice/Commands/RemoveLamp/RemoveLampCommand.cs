using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;

namespace BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.RemoveLamp
{
    public sealed record RemoveLampCommand(Guid id): IRequest<Result<Guid>>;
}
