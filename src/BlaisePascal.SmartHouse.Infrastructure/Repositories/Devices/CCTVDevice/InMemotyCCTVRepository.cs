using BlaisePascal.SmartHouse.Domain.Devices.CCTV;
using BlaisePascal.SmartHouse.Domain.Devices.CCTV.Repositories;
using BlaisePascal.SmartHouse.SharedKernel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Infrastructure.Repositories.Devices.CCTVDevice
{
    public class InMemotyCCTVRepository : ICCTVRepository
    {
        private readonly List<CCTV> _cctvs;

        public InMemotyCCTVRepository()
        {
            _cctvs = new List<CCTV>();
        }

        public Result Add(CCTV cctv)
        {
            if(cctv == null)
                return Result.Failure(new Error("InMemotyCCTVRepository.Add", "CCTV cannot be null", ErrorType.Problem));

            _cctvs.Add(cctv);
            return Result.Success();
        }

        public Result<List<CCTV>> GetAll()
        {
            if (_cctvs.Count == 0)
                return Result.Failure<List<CCTV>>(new Error("InMemotyCCTVRepository.Add", "No CCTVs in repository", ErrorType.NotFound));

            return Result.Success(_cctvs);
        }

        public Result<CCTV> GetById(Guid id)
        {
            foreach (var cctv in _cctvs)
            {
                if (cctv.Id == id)
                    return Result.Success(cctv);
            }

            return Result.Failure<CCTV>(new Error("InMemotyCCTVRepository.GetById", "CCTV not found", ErrorType.NotFound));
        }

        public Result Remove(Guid id)
        {
            var cctv = GetById(id);
            if(cctv.IsFailure)
                return Result.Failure(cctv.Error);

            _cctvs.Remove(cctv.Value);
            return Result.Success();
        }

        public Result Update(CCTV cctv)
        {
            if(cctv == null)
                return Result.Failure(new Error("InMemotyCCTVRepository.Update", "CCTV cannot be null", ErrorType.Problem));

            return Result.Success();
        }
    }
}
