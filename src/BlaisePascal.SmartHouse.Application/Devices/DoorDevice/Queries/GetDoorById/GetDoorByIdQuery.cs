using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.DeviceMapper;
using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.Door;
using BlaisePascal.SmartHouse.Domain.Devices.Door.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Queries.GetDoorById
{
    public sealed record GetDoorByIdQuery(Guid id): IRequest<Result<DoorDto>>;
}
