using Microsoft.AspNetCore.Mvc;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RevenueDetailsReportController : NaavaControllerBase
    {
        private readonly IRevenueDetailsReportService _Service;
        private IWebHostEnvironment _webHostingEnvironment;

        public RevenueDetailsReportController(IRevenueDetailsReportService service, IWebHostEnvironment webHostingEnvironment, ILogger<RevenueDetailsReportController> logger)
        {
            _Service = service;
            _webHostingEnvironment = webHostingEnvironment;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("Get Revenue report {@Get}", filterCondition);
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }
    }
}
