using FactoryPattern.Objects;

namespace FactoryPattern.Interfaces
{
    public interface IProcessInformation
    {
        public Task<VehicleProperties> ReturnData(VehicleObject vehicleObject);
    }
}
