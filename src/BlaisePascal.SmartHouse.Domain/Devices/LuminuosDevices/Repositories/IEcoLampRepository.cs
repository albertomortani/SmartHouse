using BlaisePascal.SmartHouse.Domain.Devices.LuminuosDevices;
using BlaisePascal.SmartHouse.SharedKernel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories
{
    public  interface IEcoLampRepository
    {
        Result Add(EcoLamp ecoLamp);
        Result Update(EcoLamp ecoLamp);
        Result Remove(Guid id);
        EcoLamp GetById(Guid id);
        List<EcoLamp> GetAll();
    }
}
