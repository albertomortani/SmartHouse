using BlaisePascal.SmartHouse.Domain.Devices.Abstraction;
using BlaisePascal.SmartHouse.Domain.Devices.Door.ValueObjects;
using BlaisePascal.SmartHouse.SharedKernel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.Domain.Devices.Door
{
    public static class DoorValidator
    {
        public static Result CheckIsOn(DeviceStatus status)
        {
            if (status != DeviceStatus.On)
                return Result.Failure(new Error("DoorValidator.CheckIsOn", "Cannot modify the door when device is off", ErrorType.Validation));
            return Result.Success();
        }

        public static Result CanOpen(DoorStatus doorStatus)
        {
            if (doorStatus != DoorStatus.Closed)
                return Result.Failure(new Error("DoorValidator.CanOpen", "The door must be closed", ErrorType.Validation));
            return Result.Success();
        }

        public static Result CanClose(DoorStatus doorStatus)
        {
            if (doorStatus != DoorStatus.Open)
                return Result.Failure(new Error("DoorValidator.CanClose", "The door must be open", ErrorType.Validation));
            return Result.Success();
        }

        public static Result CanLock(DoorStatus doorStatus)
        {
            return CanOpen(doorStatus);
        }

        public static Result IsPasswordRight(Password rightPassword, Password password)
        {
            if (!(rightPassword == password))
                return Result.Failure(new Error("DoorValidator.IsPasswordRight", "The password is wrong", ErrorType.Validation));
            else 
                return Result.Success();
        }

        public static Result CanUnlock(DoorStatus doorStatus)
        {
            if (doorStatus != DoorStatus.Locked)
                return Result.Failure(new Error("DoorValidator.CanUnlock", "The door must be locekd", ErrorType.Validation));
            return Result.Success();
        }
    }
}
