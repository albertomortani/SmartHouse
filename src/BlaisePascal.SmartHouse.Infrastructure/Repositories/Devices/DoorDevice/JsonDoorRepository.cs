using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.DeviceMapper;
using BlaisePascal.SmartHouse.Application.Devices.DoorDevice.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.Door;
using BlaisePascal.SmartHouse.Domain.Devices.Door.Repositories;
using BlaisePascal.SmartHouse.Infrastructure.Helper;
using BlaisePascal.SmartHouse.SharedKernel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Infrastructure.Repositories.Devices.DoorDevice
{
    public class JsonDoorRepository : IDoorRepository
    {
        private readonly string _filePath;
        private List<Door> _doors = new();

        public JsonDoorRepository(string fileName = "doors.json")
        {
            var root = LocalPathHelper.GetSolutionRoot();
            var dataFolder = Path.Combine(root, "data");

            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            _filePath = Path.Combine(dataFolder, fileName);
            _doors = Load();
        }

        private List<Door> Load()
        {
            if (!File.Exists(_filePath))
                return new List<Door>();

            var json = File.ReadAllText(_filePath);
            var dtos = JsonSerializer.Deserialize<List<DoorDto>>(json) ?? new();
            return dtos.Select(DoorMapper.ToDomain).ToList();
        }

        public Result<List<Door>> GetAll()
        {
            if (_doors.Count == 0)
                return Result.Failure<List<Door>>(new Error("JsonDoorRepository.GetAll", "No doors in repository", ErrorType.NotFound));
            return Result.Success(_doors);
        }

        public Result<Door> GetById(Guid id)
        {
            foreach (var door in _doors)
            {
                if (door.Id == id)
                    return Result.Success(door);
            }
            return Result.Failure<Door>(new Error("JsonDoorRepository.GetById", "Door not found", ErrorType.NotFound));
        }

        public Result Add(Door door)
        {
            if (door == null)
                return Result.Failure(new Error("JsonDoorRepository.Add", "Door cannot be null", ErrorType.Problem));

            _doors.Add(door);
            Save();
            return Result.Success();
        }

        public Result Remove(Guid id)
        {
            var door = GetById(id);
            if (door.IsFailure)
                return Result.Failure(door.Error);

            _doors.Remove(door.Value);
            Save();
            return Result.Success();
        }

        public void Save()
        {
            var dtos = _doors.Select(DoorMapper.ToDto).ToList();
            var json = JsonSerializer.Serialize(dtos, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

        public Result Update(Door door)
        {
            if (door == null)
                return Result.Failure(new Error("JsonDoorRepository.Update", "Door cannot be null", ErrorType.Problem));

            Save();
            return Result.Success();
        }
    }
}