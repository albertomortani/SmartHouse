using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.DeviceMapper;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.AirConditionerDevice.Commands.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.AirConditioner.Repositories;
using BlaisePascal.SmartHouse.Infrastructure.Helper;
using BlaisePascal.SmartHouse.SharedKernel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Infrastructure.Repositories.Devices.HeatDevices.AirConditionerDevice
{
    public class JsonAirConditionerRepository : IAirConditionerRepository
    {
        private readonly string _filePath;
        private List<AirConditioner> _airConditioners = new();

        public JsonAirConditionerRepository(string fileName = "airconditioners.json")
        {
            var root = LocalPathHelper.GetSolutionRoot();
            var dataFolder = Path.Combine(root, "data");

            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            _filePath = Path.Combine(dataFolder, fileName);
            _airConditioners = Load();
        }

        private List<AirConditioner> Load()
        {
            if (!File.Exists(_filePath))
                return new List<AirConditioner>();

            var json = File.ReadAllText(_filePath);
            var dtos = JsonSerializer.Deserialize<List<AirConditionerDto>>(json) ?? new();
            return dtos.Select(AirConditionerMapper.ToDomain).ToList();
        }

        public Result<List<AirConditioner>> GetAll()
        {
            if (_airConditioners.Count == 0)
                return Result.Failure<List<AirConditioner>>(new Error("JsonAirConditionerRepository.GetAll", "No air conditioners in repository", ErrorType.NotFound));
            return Result.Success(_airConditioners);
        }

        public Result<AirConditioner> GetById(Guid id)
        {
            foreach (var ac in _airConditioners)
            {
                if (ac.Id == id)
                    return Result.Success(ac);
            }
            return Result.Failure<AirConditioner>(new Error("JsonAirConditionerRepository.GetById", "Air conditioner not found", ErrorType.NotFound));
        }

        public Result Add(AirConditioner airConditioner)
        {
            if (airConditioner == null)
                return Result.Failure(new Error("JsonAirConditionerRepository.Add", "Air conditioner cannot be null", ErrorType.Problem));

            _airConditioners.Add(airConditioner);
            Save();
            return Result.Success();
        }

        public Result Remove(Guid id)
        {
            var ac = GetById(id);
            if (ac.IsFailure)
                return Result.Failure(ac.Error);

            _airConditioners.Remove(ac.Value);
            Save();
            return Result.Success();
        }

        public void Save()
        {
            var dtos = _airConditioners.Select(AirConditionerMapper.ToDto).ToList();
            var json = JsonSerializer.Serialize(dtos, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

        public Result Update(AirConditioner airConditioner)
        {
            if (airConditioner == null)
                return Result.Failure(new Error("JsonAirConditionerRepository.Update", "Air conditioner cannot be null", ErrorType.Problem));

            Save();
            return Result.Success();
        }
    }
}