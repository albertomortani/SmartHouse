using BlaisePascal.SmartHouse.Application.Devices.Luminuos.Lamps.Queries;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.DeviceMapper;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.Lamps.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Queries.GetLampById
{
    public sealed class GetLampByIdQueryHandler : IRequestHandler<GetLampByIdQuery, Result<LampDto>>
    {
        private readonly ILampRepository _lampRepository;

        public GetLampByIdQueryHandler(ILampRepository repository)
        {
            _lampRepository = repository;
        }
        public Task Handle(Result<LampDto> request, CancellationToken cancellationToken)
        {
            var result = 
        }

        public Task<Result<LampDto>> Handle(GetLampByIdQuery request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
