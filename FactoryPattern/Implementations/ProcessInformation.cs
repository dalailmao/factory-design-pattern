using FactoryPattern.Interfaces;
using FactoryPattern.Objects;
using static FactoryPattern.ApplicationConstants;

namespace FactoryPattern.Implementations
{
    public class ProcessInformation : IProcessInformation
    {
        private readonly Func<CarTypes, IReturnVehicle> vehicleDelegate;
        public ProcessInformation(Func<CarTypes, IReturnVehicle> vehicleDelegate)
        {
            this.vehicleDelegate = vehicleDelegate;
        }
        public async Task<VehicleProperties> ReturnData(VehicleObject vehicleObject)
        {
            var finalObject = vehicleDelegate((CarTypes)Enum.Parse(typeof(CarTypes), vehicleObject.Type));
            var result = await finalObject.ReturnDataInfo(vehicleObject).ConfigureAwait(true);
            return result;
        }
    }
}
