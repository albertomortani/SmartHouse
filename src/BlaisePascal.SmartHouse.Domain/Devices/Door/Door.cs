using BlaisePascal.SmartHouse.Domain.Devices.Abstraction;
using BlaisePascal.SmartHouse.Domain.Devices.Abstraction.ValueObjects;
using BlaisePascal.SmartHouse.Domain.Devices.Door.ValueObjects;
using BlaisePascal.SmartHouse.SharedKernel;

namespace BlaisePascal.SmartHouse.Domain.Devices.Door
{
    public class Door : AbstractDevice
    {

        public DoorStatus DoorStatus { get; private set; }
        public Password Password { get; private set; }

        public Door(Name name, Password password) : base(name)
        {
            Password = password;
            DoorStatus = DoorStatus.Closed;
        }

        public Door(Guid id, Name name, DeviceStatus deviceStatus, DateTime creationHour, DateTime lastModified, DoorStatus doorStatus, Password password) : base(id, name, deviceStatus, creationHour, lastModified)
        {
            DoorStatus = doorStatus;
            Password = password;
        }

        public Result Open()
        {
            var check = DoorValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            var can = DoorValidator.CanOpen(DoorStatus);
            if (can.IsFailure) return can;

            DoorStatus = DoorStatus.Open;
            LastModified = DateTime.Now;
            return Result.Success();
        }

        public Result Close()
        {
            var check = DoorValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            var can = DoorValidator.CanClose(DoorStatus);
            if (can.IsFailure) return can;

            DoorStatus = DoorStatus.Closed;
            LastModified = DateTime.Now;
            return Result.Success();
        }

        public Result Lock()
        {
            var check = DoorValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            var can = DoorValidator.CanLock(DoorStatus);
            if (can.IsFailure) return can;

            DoorStatus = DoorStatus.Locked;
            LastModified = DateTime.Now;
            return Result.Success();
        }

        public Result Unlock(Password password)
        {
            var check = DoorValidator.CheckIsOn(DeviceStatus);
            if (check.IsFailure) return check;

            var can = DoorValidator.CanUnlock(DoorStatus);
            if (can.IsFailure) return can;

            var passwordCheck = DoorValidator.IsPasswordRight(Password, password);
            if (passwordCheck.IsFailure) return passwordCheck;

            DoorStatus = DoorStatus.Closed;
            LastModified = DateTime.Now;
            return Result.Success();
        }

        public Result ChangePassword(Password oldPassword, Password newPassword)
        {
            DoorValidator.CheckIsOn(DeviceStatus);
            var checkResult = DoorValidator.IsPasswordRight(Password, oldPassword);
            if (checkResult.IsFailure)
                return Result.Failure(checkResult.Error);
            Password = newPassword;
            LastModified = DateTime.Now;
            return Result.Success();
        }
    }
}
