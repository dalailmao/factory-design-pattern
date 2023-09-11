using FactoryPattern.Interfaces;
using FactoryPattern.Objects;

namespace FactoryPattern.Implementations
{
    public class ReturnSedan : IReturnVehicle
    {
        public async Task<VehicleProperties> ReturnDataInfo(VehicleObject vehicleObject)
        {
            var result = new VehicleProperties()
            {
                Type = vehicleObject.Type,
                Name = "Civic",
                Price = 5000000,
                Tyres = 4
            };
            return result;
        }
    }
}
