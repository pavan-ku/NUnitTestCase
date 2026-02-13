using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.PunchClock;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PunchClockController : NaavaControllerBase
    {
        private readonly IPunchClockService _Service;
        public PunchClockController(IPunchClockService Service)
        {
            _Service = Service;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of PunchClockIn");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] PunchClockInRequest model)
        {
            Log.Information("Create PunchClockIn {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] PunchClockOutRequest model)
        {
            Log.Information("Update PunchClockIn {@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete PunchClockIn with id {@id}", id);
            var result = await _Service.DeleteAsync(id);
            return Ok(result);
        }
    }
}
