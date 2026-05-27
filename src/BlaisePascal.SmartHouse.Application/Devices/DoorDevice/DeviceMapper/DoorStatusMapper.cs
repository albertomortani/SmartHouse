using BlaisePascal.SmartHouse.Domain.Devices.Door;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.DoorDevice.DeviceMapper
{
    public class DoorStatusMapper
    {
        public static string ToDto(DoorStatus status)
        {
            return status switch
            {
                DoorStatus.Open => "Open",
                DoorStatus.Closed => "Closed",
                DoorStatus.Locked => "Locked",
                _ => throw new ArgumentException("Invalid status value")
            };
        }

        public static DoorStatus ToDomain(string status)
        {
            return status switch
            {
                "Open" => DoorStatus.Open,
                "Closed" => DoorStatus.Closed,
                "Locked" => DoorStatus.Locked,
                _ => throw new ArgumentException("Invalid status value")
            };
        }
    }
}
