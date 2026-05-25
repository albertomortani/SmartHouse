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

namespace BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Queries.GetAllAirConditioners
{
    public sealed class GetAllAirConditionersQueryHandler : IRequestHandler<GetAllAirConditionersQuery, Result<List<AirConditionerDto>>>
    {
        private readonly IAirConditionerRepository _airConditionerRepository;

        public GetAllAirConditionersQueryHandler(IAirConditionerRepository repository)
        {
            _airConditionerRepository = repository;
        }
        public Task<Result<List<AirConditionerDto>>> Handle(GetAllAirConditionersQuery request, CancellationToken cancellationToken)
        {
            var airConditioners = _airConditionerRepository.GetAll();
            if (airConditioners.IsFailure)
                return Task.FromResult(Result.Failure<List<AirConditionerDto>>(airConditioners.Error));

            List<AirConditionerDto> dtos = new();
            foreach(var airConditioner in airConditioners.Value)
            {
                dtos.Add(AirConditionerMapper.ToDto(airConditioner));
            }

            return Task.FromResult(Result.Success(dtos));
        }
    }

}
