using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.DimmerLamp
{
    public class DimmerLampCommand
    {
        private readonly ILampRepository _repository;

        public DimmerLampCommand(ILampRepository lampRepository)
        {
            _repository = lampRepository;
        }

        public void Execute(Guid id, int brightness)
        {
            var lamp = _repository.GetById(id);
            if (lamp != null)
            {
                lamp.Dimmer(brightness);
                _repository.Update(lamp);
            }
        }
    }
}
