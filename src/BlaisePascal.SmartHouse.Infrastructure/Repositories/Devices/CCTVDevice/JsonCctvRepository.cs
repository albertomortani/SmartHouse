using BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.DeviceMapper;
using BlaisePascal.SmartHouse.Application.Devices.CCTVDevice.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.CCTV;
using BlaisePascal.SmartHouse.Domain.Devices.CCTV.Repositories;
using BlaisePascal.SmartHouse.Infrastructure.Helper;
using BlaisePascal.SmartHouse.SharedKernel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Infrastructure.Repositories.Devices.CCTVDevice
{
    public class JsonCCTVRepository : ICCTVRepository
    {
        private readonly string _filePath;
        private List<CCTV> _cctvs = new();

        public JsonCCTVRepository(string fileName = "cctvs.json")
        {
            var root = LocalPathHelper.GetSolutionRoot();
            var dataFolder = Path.Combine(root, "data");

            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            _filePath = Path.Combine(dataFolder, fileName);
            _cctvs = Load();
        }

        private List<CCTV> Load()
        {
            if (!File.Exists(_filePath))
                return new List<CCTV>();

            var json = File.ReadAllText(_filePath);
            var dtos = JsonSerializer.Deserialize<List<CCTVDto>>(json) ?? new();
            return dtos.Select(CCTVMapper.ToDomain).ToList();
        }

        public Result<List<CCTV>> GetAll()
        {
            if (_cctvs.Count == 0)
                return Result.Failure<List<CCTV>>(new Error("JsonCCTVRepository.GetAll", "No CCTV devices in repository", ErrorType.NotFound));
            return Result.Success(_cctvs);
        }

        public Result<CCTV> GetById(Guid id)
        {
            foreach (var cctv in _cctvs)
            {
                if (cctv.Id == id)
                    return Result.Success(cctv);
            }
            return Result.Failure<CCTV>(new Error("JsonCCTVRepository.GetById", "CCTV device not found", ErrorType.NotFound));
        }

        public Result Add(CCTV cctv)
        {
            if (cctv == null)
                return Result.Failure(new Error("JsonCCTVRepository.Add", "CCTV device cannot be null", ErrorType.Problem));

            _cctvs.Add(cctv);
            Save();
            return Result.Success();
        }

        public Result Remove(Guid id)
        {
            var cctv = GetById(id);
            if (cctv.IsFailure)
                return Result.Failure(cctv.Error);

            _cctvs.Remove(cctv.Value);
            Save();
            return Result.Success();
        }

        public void Save()
        {
            var dtos = _cctvs.Select(CCTVMapper.ToDto).ToList();
            var json = JsonSerializer.Serialize(dtos, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

        public Result Update(CCTV cctv)
        {
            if (cctv == null)
                return Result.Failure(new Error("JsonCCTVRepository.Update", "CCTV device cannot be null", ErrorType.Problem));

            Save();
            return Result.Success();
        }
    }
}