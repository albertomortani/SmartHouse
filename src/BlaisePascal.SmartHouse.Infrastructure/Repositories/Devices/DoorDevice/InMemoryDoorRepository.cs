using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.Door;
using BlaisePascal.SmartHouse.Domain.Devices.Door.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.Door.ValueObjects;
using BlaisePascal.SmartHouse.SharedKernel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Infrastructure.Repositories.Devices.DoorDevice
{
    public class InMemoryDoorRepository: IDoorRepository
    {
        private readonly List<Door> _doors;
        
        public InMemoryDoorRepository()
        {
            _doors = new List<Door>();
            {
                new Door(Name.CreateNew("Door 1"), Password.CreateNew("1234"));
                new Door(Name.CreateNew("Door 2"), Password.CreateNew("1234"));
                new Door(Name.CreateNew("Door 3"), Password.CreateNew("1234"));
            }
        }

        public Result<List<Door>> GetAll()
        {
            if(_doors.Count == 0)
                return Result.Failure<List<Door>>(new Error("InMemoryDoorRepository.GetAll", "No lamps in repository", ErrorType.NotFound));
            return _doors;
        }

        public Result<Door> GetById(Guid id)
        {
            foreach (var door in _doors)
            {
                if (door.Id == id)
                {
                    return Result.Success(door);
                }
            }

            return Result.Failure<Door>(new Error("InMemoryDoorRepository.GetById", "Door not found", ErrorType.NotFound));
        }

        public Result Add(Door door)
        {
            if(door == null)
            {
                return Result.Failure(new Error("InMemoryDoorRepository.Add", "Door cannot be null", ErrorType.Problem));
            }

            _doors.Add(door);
            return Result.Success();
        }

        public Result Remove(Guid id)
        {
            var door = GetById(id);
            if(door.IsFailure)
            {
                return Result.Failure(door.Error);
            }

            _doors.Remove(door.Value);
            return Result.Success();
        }

        public Result Update(Door door)
        {
            if(door == null)
            {
                Result.Failure(new Error("InMemoryDoorRepository.Update", "Door cannot be null", ErrorType.Problem));
            }

            return Result.Success();
        }
    }
}
