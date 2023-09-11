using FactoryPattern.Interfaces;
using FactoryPattern.Objects;

namespace FactoryPattern.Implementations
{
    public class ReturnBike : IReturnVehicle
    {
        public async Task<VehicleProperties> ReturnDataInfo(VehicleObject vehicleObject)
        {
            var result = new VehicleProperties()
            {
                Type = vehicleObject.Type,
                Name = "Apache",
                Price = 100000,
                Tyres = 2
            };
            return result;
        }
    }
}
