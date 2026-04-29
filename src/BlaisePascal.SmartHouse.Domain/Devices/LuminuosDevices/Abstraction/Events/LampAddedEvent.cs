using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Abstraction;
using BlaisePascal.SmartHouse.SharedKernel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Domain.Devices.LuminuosDevices.Abstraction.Events
{
    public sealed class LampAddedEvent : DomainEvent
    {
        public Guid LampId { get; }

        public LampAddedEvent(Guid lampId)
        {
            LampId = lampId;
        }

    }
}
