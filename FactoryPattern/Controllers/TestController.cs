using FactoryPattern.Interfaces;
using FactoryPattern.Objects;
using Microsoft.AspNetCore.Mvc;

namespace FactoryPattern.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly IProcessInformation processInformation;
        public TestController(IProcessInformation processInformation)
        {
            this.processInformation = processInformation ?? throw new ArgumentNullException(nameof(processInformation));
        }
        [HttpPost]
        public async Task<IActionResult> GetCarDetails([FromBody] VehicleObject vehicleObject)
        {
            var result = await processInformation.ReturnData(vehicleObject).ConfigureAwait(true);
            return Ok(result);
        }
    }
}
