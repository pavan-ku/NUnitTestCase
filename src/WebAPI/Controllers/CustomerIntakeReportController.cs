using Microsoft.AspNetCore.Mvc;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerIntakeReportController : NaavaControllerBase
    {
        private readonly ICustomerIntakeReportService _Service;
        public CustomerIntakeReportController(ICustomerIntakeReportService Service)
        {
            _Service = Service;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of CustomerIntakeReport");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }
    }
}
