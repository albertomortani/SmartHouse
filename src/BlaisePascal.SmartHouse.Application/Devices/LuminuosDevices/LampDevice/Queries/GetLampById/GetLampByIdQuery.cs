using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.DeviceMapper;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.Lamps.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;

namespace BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Queries.GetLampById
{
    /*public class GetLampByIdQuery
    {
        private readonly ILampRepository _repository;

        public GetLampByIdQuery(ILampRepository lampRepository)
        {
            _repository = lampRepository;
        }

        public LampDto Execute(Guid id)
        {
            return LampMapper.ToDto(_repository.GetById(id));
        }
    }*/

    public sealed record GetLampByIdQuery(Guid Id) : IRequest<Result<LampDto>>;
}