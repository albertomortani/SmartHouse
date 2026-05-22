using BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.Lamps.Dto;
using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.LuminuosDevices;
using BlaisePascal.SmartHouse.SharedKernel;
using System.Security.Cryptography.X509Certificates;


namespace BlaisePascal.SmartHouse.Infrastructure.Repositories.InMemory.Devices.LuminousDevices
{
    public class InMemoryLampRepository: ILampRepository
    {
        private readonly List<Lamp> _lamps;

        public InMemoryLampRepository()
        {
            _lamps = new List<Lamp> {
            new Lamp(Name.CreateNew("Pascal Lamp")),
            new Lamp(Name.CreateNew("Blaise Lamp")),
            new Lamp(Name.CreateNew("Pulga Lamp")),
            };
        }

        public Result<List<Lamp>> GetAll()
        {
            if(_lamps.Count == 0)
                return Result.Failure<List<Lamp>>(new Error("InMemoryLampRepository.GetAll", "No lamps in repository", ErrorType.NotFound));

            return Result.Success(_lamps);
        }

        public Result<Lamp> GetById(Guid id)
        {
            foreach(Lamp lamp in _lamps)
            {
                if (lamp.Id == id)
                    return Result.Success(lamp);
            }

            return Result.Failure<Lamp>(new Error("InMemoryLampRepository.GetById", "Lamp not found", ErrorType.NotFound)) ;
        }

        public Result Add(Lamp lamp)
        {
            if(lamp == null)
                return Result.Failure(new Error("InMemoryLampRepository.Add", "Lamp cannot be null", ErrorType.Problem));

            _lamps.Add(lamp);
            return Result.Success();
        }

        public Result Remove(Guid id)
        {
            var lamp = GetById(id);
            if (lamp.IsSuccess)
            {
                _lamps.Remove(lamp.Value);
                return Result.Success();
            }

            return Result.Failure(new Error("InMemoryLampRepository.Remove", "Lamp cannot be null", ErrorType.Failure));

        }

        public Result Update(Lamp lamp)
        {
            if(lamp == null)
                return Result.Failure(new Error("InMemoryLampRepository.Update", "Lamp cannot be null", ErrorType.NotFound));

            return Result.Success();
        }

    }
}
