using Microsoft.AspNetCore.Mvc;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PipelineReportController : NaavaControllerBase
    {
        private readonly IPipelineReportService _Service;
        private IWebHostEnvironment _webHostingEnvironment;

        public PipelineReportController(IPipelineReportService service, IWebHostEnvironment webHostingEnvironment)
        {
            _Service = service;
            _webHostingEnvironment = webHostingEnvironment;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("Pipeline report");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }
    }
}
