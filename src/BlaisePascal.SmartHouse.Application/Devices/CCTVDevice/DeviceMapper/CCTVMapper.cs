using BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.Dto;
using BlaisePascal.SmartHouse.Application.Devices.StatusMapper;
using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.CCTV;
using BlaisePascal.SmartHouse.Domain.Devices.CCTV.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.DeviceMapper
{
    public class CCTVMapper
    {
        public static CCTVDto ToDto(CCTV cctv)
        {
            return new CCTVDto
            {
                Id = cctv.Id,
                Name = cctv.Name.Value,
                DeviceStatus = DeviceStatusMapper.ToDto(cctv.DeviceStatus),
                IsRecording = cctv.IsRecording,
                ZoomValue = cctv.ZoomValue.Value,
                RotationDegrees = cctv.RotationDegrees.Value,
                CreationHour = cctv.CreationHour,
                LastModified = cctv.LastModified
            };
        }

        public static CCTV ToDomain(CCTVDto cctvDto)
        {
            return new CCTV(
                cctvDto.Id,
                Name.CreateNew(cctvDto.Name),
                DeviceStatusMapper.ToDomain(cctvDto.DeviceStatus),
                cctvDto.IsRecording,
                Zoom.CreateNew(cctvDto.ZoomValue),
                Rotation.CreateNew(cctvDto.RotationDegrees),
                cctvDto.CreationHour,
                cctvDto.LastModified
            );
        }
    }
}
