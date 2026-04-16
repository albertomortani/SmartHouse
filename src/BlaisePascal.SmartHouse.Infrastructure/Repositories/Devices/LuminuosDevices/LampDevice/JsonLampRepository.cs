using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.DeviceMapper;
using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.Lamps.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.LuminuosDevices;
using BlaisePascal.SmartHouse.Infrastructure.Helper;

namespace BlaisePascal.SmartHouse.Infrastructure.Repositories.Devices.LuminuosDevices.LampDevice
{
    public class JsonLampRepository: ILampRepository
    {
        private readonly string _filePath;
        private List<Lamp> _lamps;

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
            return dtos.Select(LampMapper.ToDomain).ToList();
        }
        public List<Lamp> GetAll() => _lamps;

        public Lamp GetById(Guid id) => _lamps.FirstOrDefault(l => l.Id == id);

        public void Add(Lamp lamp)
        {
            if (lamp != null)
            {
                _lamps.Add(lamp);
                Save();
            }
        }

        public void Remove(Guid id)
        {
            var lamp = GetById(id);
            if (lamp != null)
            {
                _lamps.Remove(lamp);
                Save();
            }
        }

        public void Save()
        {
            var dtos = _lamps.Select(LampMapper.ToDto).ToList();

            var json = JsonSerializer.Serialize(dtos,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(_filePath, json);
        }

        public void Update(Lamp lamp) => Save();
    }
}
