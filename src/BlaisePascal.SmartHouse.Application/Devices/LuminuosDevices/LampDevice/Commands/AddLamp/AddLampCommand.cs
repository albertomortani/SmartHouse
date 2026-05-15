using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Abstraction;
using BlaisePascal.SmartHouse.Domain.Devices.Illumination.Repositories;
using BlaisePascal.SmartHouse.Domain.Devices.LuminuosDevices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Application.Devices.LuminuosDevices.LampDevice.Commands.AddLamp
{
    /*public class AddLampCommand
    {
        private readonly ILampRepository _repository;

        public AddLampCommand(ILampRepository lampRepository)
        {
            _repository = lampRepository;
        }


        public void Execute(string lampName)
        {
            _repository.Add(new Lamp(Name.CreateNew(lampName)));
        }

        public void Execute(string lampName, int brightness)
        {
            _repository.Add(new Lamp(Brightness.CreateNewNormal(brightness), Name.CreateNew(lampName)));
        }
    }*/

    public sealed record AddLampCommand(string Name) : IRequest<Result>;
}