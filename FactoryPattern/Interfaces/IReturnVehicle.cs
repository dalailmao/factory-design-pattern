using FactoryPattern.Objects;

namespace FactoryPattern.Interfaces
{
    public interface IReturnVehicle
    {
        public Task<VehicleProperties> ReturnDataInfo(VehicleObject vehicleObject);
    }
}
