using Microsoft.AspNetCore.Mvc;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskReportController : NaavaControllerBase
    {
        private readonly ITaskReportService _Service;
        private IWebHostEnvironment _webHostingEnvironment;

        public TaskReportController(ITaskReportService service, IWebHostEnvironment webHostingEnvironment)
        {
            _Service = service;
            _webHostingEnvironment = webHostingEnvironment;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("Task report");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }
    }
}
