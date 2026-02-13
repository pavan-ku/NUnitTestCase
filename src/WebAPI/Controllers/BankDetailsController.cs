using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.BankDetails;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BankDetailsController : NaavaControllerBase
    {
        private readonly IBankDetailsService _Service;
        public BankDetailsController(IBankDetailsService Service)
        {
            _Service = Service;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of BankDetails");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] BankDetailsRequest model)
        {
            Log.Information("Create BankDetails {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] BankDetailsRequest model)
        {
            Log.Information("Update BankDetails {@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

    }
}
