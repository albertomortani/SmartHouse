using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.DeviceMapper;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Queries.GetAirConditionerById
{
    public sealed class GetAirConditionerByIdQueryHandler: IRequestHandler<GetAirConditionerByIdQuery, Result<AirConditionerDto>>
    {
        private readonly IAirConditionerRepository _airConditionerRepository;

        public GetAirConditionerByIdQueryHandler(IAirConditionerRepository repository)
        {
            _airConditionerRepository = repository;
        }

        public Task<Result<AirConditionerDto>> Handle(GetAirConditionerByIdQuery request, CancellationToken cancellationToken)
        {
            var airConditioner = _airConditionerRepository.GetById(request.id);
            if (airConditioner.IsFailure)
                return Task.FromResult(Result.Failure<AirConditionerDto>(airConditioner.Error));

            return Task.FromResult(Result.Success(AirConditionerMapper.ToDto(airConditioner.Value)));
        }
    }
}
