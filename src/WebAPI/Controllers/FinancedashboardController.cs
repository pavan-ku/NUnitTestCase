using Microsoft.AspNetCore.Mvc;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FinancedashboardController : NaavaControllerBase
    {
        private readonly IFinancedashboardService _financedashboardService;
        private IWebHostEnvironment _webHostingEnvironment;

        public FinancedashboardController(IFinancedashboardService financedashboardService, IWebHostEnvironment webHostingEnvironment)
        {
            _financedashboardService = financedashboardService;
            _webHostingEnvironment = webHostingEnvironment;

        }
        [HttpPost("GetFinanceDashboradInDateRange")]
        public async Task<IActionResult> GetFinanceDashboardinRange(DateTime StartDate, DateTime EndDate)
        {
            Log.Information("Retrieve Financedashboard {@StartDate,@EndDate}", StartDate, EndDate);
            var daily = await _financedashboardService.GetFinanceInDateRange(StartDate, EndDate);
            return Ok(daily.APIResponse);
        }
        [HttpPost("GetFinanceDashborad")]
        public async Task<IActionResult> GetFianaceDashboard([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Financedashboard");
            var daily = await _financedashboardService.GetFinanceDashboard(filterCondition);
            return Ok(daily.APIResponse);
        }


    }
}
