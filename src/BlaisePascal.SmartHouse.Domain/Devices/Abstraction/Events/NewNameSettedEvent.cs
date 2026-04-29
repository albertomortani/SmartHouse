using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Abstraction;
using BlaisePascal.SmartHouse.SharedKernel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Domain.Devices.Abstraction.Events
{
    public sealed class NewNameSettedEvent : DomainEvent
    {
        public Guid DeviceId { get; }
        public Name OldValue { get; }
        public Name NewValue { get; }

        public NewNameSettedEvent(Guid deviceId, Name oldValue, Name newValue)
        {
            DeviceId = deviceId;
            OldValue = oldValue;
            NewValue = newValue;
        }

    }
}
