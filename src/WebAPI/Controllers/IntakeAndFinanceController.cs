using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.IntakeAndFinance;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IntakeAndFinanceController : NaavaControllerBase
    {
        private readonly IIntakeAndFinanceService _Service;
        public IntakeAndFinanceController(IIntakeAndFinanceService Service)
        {
            _Service = Service;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of IntakeAndFinance");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] IntakeAndFinanceRequest model)
        {
            Log.Information("Create IntakeAndFinance {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] IntakeAndFinanceRequest model)
        {
            Log.Information("Update IntakeAndFinance {@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
    }
}
