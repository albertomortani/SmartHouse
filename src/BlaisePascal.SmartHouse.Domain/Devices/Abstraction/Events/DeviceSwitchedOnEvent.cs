using BlaisePascal.SmartHouse.SharedKernel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Domain.Devices.Abstraction.Events
{
    public sealed class DeviceSwitchedOnEvent : DomainEvent
    {
        public Guid DeviceId { get; }

        public DeviceSwitchedOnEvent(Guid deviceId)
        {
            DeviceId = deviceId;
        }
    }
}
