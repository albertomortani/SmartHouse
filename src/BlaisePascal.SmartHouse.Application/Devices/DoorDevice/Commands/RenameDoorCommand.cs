using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.Door.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Commands
{
    public class RenameDoorCommand
    {
        private readonly IDoorRepository _repository;

        public RenameDoorCommand(IDoorRepository repository)
        {
            _repository = repository;
        }

        public void Execute(string name, Guid id)
        {
            var door = _repository.GetById(id);
            if (door != null)
            {
                door.Rename(Name.CreateNew(name));
                _repository.Update(door);
            }
        }
    }
}
