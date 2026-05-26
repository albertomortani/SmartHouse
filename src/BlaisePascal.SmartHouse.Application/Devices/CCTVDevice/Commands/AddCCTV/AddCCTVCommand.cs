using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;

namespace BlaisePascal.SmartHouse.Application.Commands.Devices.CCTVDevice.AddCCTV
{
    public record AddCCTVCommand(string Name) : IRequest<Result<Guid>>;
}

