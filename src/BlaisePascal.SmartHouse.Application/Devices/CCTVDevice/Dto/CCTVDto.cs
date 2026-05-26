using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.Dto
{
    public class CCTVDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string DeviceStatus { get; set; }
        public bool IsRecording { get; set; }
        public float ZoomValue { get; set; }
        public float RotationDegrees { get; set; }
        public DateTime CreationHour { get; set; }
        public DateTime LastModified { get; set; }
    }
}
