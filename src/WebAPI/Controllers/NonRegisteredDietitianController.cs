using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.NonRegisteredDietitian;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NonRegisteredDietitianController : NaavaControllerBase
    {
        private readonly INonRegisteredDeititanService _Service;
        public NonRegisteredDietitianController(INonRegisteredDeititanService Service)
        {
            _Service = Service;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Deititian");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] NonRegisteredDietitianRequest model)
        {
            Log.Information("Creating new Dietitian {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }
    }
}
