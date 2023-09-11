using FactoryPattern.Interfaces;
using FactoryPattern.Objects;

namespace FactoryPattern.Implementations
{
    public class ReturnSuperCar : IReturnVehicle
    {
        public async Task<VehicleProperties> ReturnDataInfo(VehicleObject vehicleObject)
        {
            var result = new VehicleProperties()
            {
                Type = vehicleObject.Type,
                Name = "Ferrari",
                Price = 20000000,
                Tyres = 4
            };
            return result;
        }
    }
}
