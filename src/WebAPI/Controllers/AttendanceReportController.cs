using Microsoft.AspNetCore.Mvc;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceReportController : NaavaControllerBase
    {
        private readonly IAttendanceReportService _Service;
        public AttendanceReportController(IAttendanceReportService Service)
        {
            _Service = Service;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of AttendanceReport");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }
    }
}
