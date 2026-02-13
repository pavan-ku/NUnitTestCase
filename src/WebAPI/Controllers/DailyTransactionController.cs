using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.DailyTransactions;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DailyTransactionController : NaavaControllerBase
    {

        private readonly IDailyTransactionService _dailyTransactionService;
        private IWebHostEnvironment _webHostingEnvironment;

        public DailyTransactionController(IDailyTransactionService dailyTransactionService, IWebHostEnvironment webHostingEnvironment)
        {
            _dailyTransactionService = dailyTransactionService;
            _webHostingEnvironment = webHostingEnvironment;
        }

        [HttpPost("getAll")]
        public async Task<IActionResult> GetByCategoryAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of DailyTransaction");
            var daily = await _dailyTransactionService.GetAsync(filterCondition);
            return Ok(daily.APIResponse);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateSurveyAsync(DailyTransactionsRequest model)
        {
            Log.Information("Create DailyTransaction {@model}", model);
            var daily = await _dailyTransactionService.CreateAsync(model);
            return Ok(daily.APIResponse);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateSurveyAsync(DailyTransactionsRequest model)
        {
            Log.Information("Update DailyTransaction {@model}", model);
            var daily = await _dailyTransactionService.UpdateAsync(model);
            return Ok(daily.APIResponse);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteSurveyAsync(int id)
        {
            Log.Information("Delete DailyTransaction {@id}", id);
            var daily = await _dailyTransactionService.DeleteAsync(id);
            return Ok(daily);
        }
    }
}
