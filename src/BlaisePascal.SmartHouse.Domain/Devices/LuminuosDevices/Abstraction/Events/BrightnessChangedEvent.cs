using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Abstraction;
using BlaisePascal.SmartHouse.SharedKernel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Domain.Devices.LuminuosDevices.Abstraction.Events
{
    public sealed class BrightnessChangedEvent : DomainEvent
    {
        public Guid LampId { get; }
        public Brightness OldValue { get; }
        public Brightness NewValue { get; }

        public BrightnessChangedEvent(Guid lampId, Brightness oldValue, Brightness newValue)
        {
            LampId = lampId;
            OldValue = oldValue;
            NewValue = newValue;
        }

    }
}
