using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.DeviceMapper;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.Lamps.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.LuminuosDevices;
using BlaisePascal.SmartHouse.Infrastructure.Helper;
using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Infrastructure.Repositories.Devices.LuminuosDevices.LampDevice
{
    public class JsonLampRepository: ILampRepository
    {
        private readonly string _filePath;
        private List<Lamp> _lamps = new List<Lamp>
        {
            new Lamp(Name.CreateNew("Pascal Lamp")),
        };

        public JsonLampRepository(string fileName = "lamps.json")
        {
            var root = LocalPathHelper.GetSolutionRoot();
            var dataFolder = Path.Combine(root, "data");

            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            _filePath = Path.Combine(dataFolder, fileName);
            _lamps = Load();
        }

        private List<Lamp> Load()
        {
            if (!File.Exists(_filePath))
                return new List<Lamp>();

            var json = File.ReadAllText(_filePath);
            var dtos = JsonSerializer.Deserialize<List<LampDto>>(json) ?? new();
            _lamps.Add(new Lamp(Name.CreateNew("pulga lamp")));
            return dtos.Select(LampMapper.ToDomain).ToList();
        }
        public Result<List<Lamp>> GetAll() 
        {
            if(_lamps.Count == 0)
                return Result.Failure<List<Lamp>>(new Error("JsonLampRepository.GetAll", "No lamps in repository", ErrorType.NotFound));
            return Result.Success(_lamps);
        }

        public Result<Lamp> GetById(Guid id)
        {
            foreach (var lamp in _lamps)
            {
                if (lamp.Id == id)
                    return Result.Success(lamp);
            }

            return Result.Failure<Lamp>(new Error("JsonLampRepository.GetById", $"Lamp not found", ErrorType.NotFound));
        }

        public Result Add(Lamp lamp)
        {
            if(lamp == null)
                return Result.Failure(new Error("JsonLampRepository.Add", "Lamp cannot be null", ErrorType.Problem));

            _lamps.Add(lamp);
            Save();
            return Result.Success();
        }

        public Result Remove(Guid id)
        {
            var lamp = GetById(id);
            if (lamp.IsFailure)
                return Result.Failure(lamp.Error);

            _lamps.Remove(lamp.Value);
            Save();
            return Result.Success();

        }

        public void Save()
        {
            var dtos = _lamps.Select(LampMapper.ToDto).ToList();

            var json = JsonSerializer.Serialize(dtos, new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(_filePath, json);
        }

        public Result Update(Lamp lamp)
        {
            if (lamp == null)
            {
                return  Result.Failure(new Error("JsonLampRepository.Update", "Lamp cannot be null", ErrorType.Problem));
            }

            Save();
            return Result.Success();
        }
    }
}
