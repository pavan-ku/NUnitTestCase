using Microsoft.AspNetCore.Mvc;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccumulatedLeaveController : NaavaControllerBase
    {
        private readonly IAccumulatedLeaveService _Service;
        public AccumulatedLeaveController(IAccumulatedLeaveService Service)
        {
            _Service = Service;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List Of Accumulated Leaves");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result?.APIResponse);
        }
    }
}
