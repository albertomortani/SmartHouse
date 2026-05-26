using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.DeviceMapper;
using BlaisePascal.SmartHouse.Application.Devices.HeatDevices.ThermostatDevice.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat;
using BlaisePascal.SmartHouse.Domain.Devices.HeatDevices.Thermostat.Repositories;
using BlaisePascal.SmartHouse.Infrastructure.Helper;
using BlaisePascal.SmartHouse.SharedKernel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Infrastructure.Repositories.Devices.HeatDevices.ThermostatDevice
{
    public class JsonThermostatRepository : IThermostatRepository
    {
        private readonly string _filePath;
        private List<Thermostat> _thermostats = new();

        public JsonThermostatRepository(string fileName = "thermostats.json")
        {
            var root = LocalPathHelper.GetSolutionRoot();
            var dataFolder = Path.Combine(root, "data");

            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            _filePath = Path.Combine(dataFolder, fileName);
            _thermostats = Load();
        }

        private List<Thermostat> Load()
        {
            if (!File.Exists(_filePath))
                return new List<Thermostat>();

            var json = File.ReadAllText(_filePath);
            var dtos = JsonSerializer.Deserialize<List<ThermostatDto>>(json) ?? new();
            return dtos.Select(ThermostatMapper.ToDomain).ToList();
        }

        public Result<List<Thermostat>> GetAll()
        {
            if (_thermostats.Count == 0)
                return Result.Failure<List<Thermostat>>(new Error("JsonThermostatRepository.GetAll", "No thermostats in repository", ErrorType.NotFound));
            return Result.Success(_thermostats);
        }

        public Result<Thermostat> GetById(Guid id)
        {
            foreach (var thermostat in _thermostats)
            {
                if (thermostat.Id == id)
                    return Result.Success(thermostat);
            }
            return Result.Failure<Thermostat>(new Error("JsonThermostatRepository.GetById", "Thermostat not found", ErrorType.NotFound));
        }

        public Result Add(Thermostat thermostat)
        {
            if (thermostat == null)
                return Result.Failure(new Error("JsonThermostatRepository.Add", "Thermostat cannot be null", ErrorType.Problem));

            _thermostats.Add(thermostat);
            Save();
            return Result.Success();
        }

        public Result Remove(Guid id)
        {
            var thermostat = GetById(id);
            if (thermostat.IsFailure)
                return Result.Failure(thermostat.Error);

            _thermostats.Remove(thermostat.Value);
            Save();
            return Result.Success();
        }

        public void Save()
        {
            var dtos = _thermostats.Select(ThermostatMapper.ToDto).ToList();
            var json = JsonSerializer.Serialize(dtos, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

        public Result Update(Thermostat thermostat)
        {
            if (thermostat == null)
                return Result.Failure(new Error("JsonThermostatRepository.Update", "Thermostat cannot be null", ErrorType.Problem));

            Save();
            return Result.Success();
        }
    }
}