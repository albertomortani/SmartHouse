using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Domain.Devices.Door.Repositories
{
    public interface IDoorRepository
    {
        Result Add(Door door);
        Result Update(Door door);
        Result Remove(Guid id);
        Door GetById(Guid id);
        List<Door> GetAll();
    }
}
