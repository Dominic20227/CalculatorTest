using CalculatorTest.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CalculatorTest.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalculatorController : ControllerBase
    {
        private readonly ISimpleCalculator _simpleCalculator;
        public CalculatorController(ISimpleCalculator simpleCalculator)
        {
            _simpleCalculator = simpleCalculator;
        }

        [HttpGet("add")]
        public ActionResult<int> Add(int start, int amount)
        {
            var output = _simpleCalculator.Add(start, amount);

            return Ok(output);
        }

        [HttpGet("subtract")]
        public ActionResult<int> Subtract(int start, int amount)
        {
            var output = _simpleCalculator.Subtract(start, amount);

            return Ok(output);
        }
    }
}
