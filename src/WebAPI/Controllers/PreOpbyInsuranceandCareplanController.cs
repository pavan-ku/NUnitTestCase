using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.PreOpbyInsuranceandCareplan;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PreOpbyInsuranceandCareplanController : NaavaControllerBase
    {
        private readonly IPreOpbyInsuranceandCareplanService _preOpbyInsuranceandCareplanService;
        public PreOpbyInsuranceandCareplanController(IPreOpbyInsuranceandCareplanService preOpbyInsuranceandCareplanService)
        {
            _preOpbyInsuranceandCareplanService = preOpbyInsuranceandCareplanService;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> Get([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of PreOpbyInsuranceandCareplan");
            var result = await _preOpbyInsuranceandCareplanService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] PreOpbyInsuranceandCareplanRequest model)
        {
            Log.Information("Create PreOpbyInsuranceandCareplan {@model}", model);
            var result = await _preOpbyInsuranceandCareplanService.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] PreOpbyInsuranceandCareplanRequest model)
        {
            Log.Information("Update PreOpbyInsuranceandCareplan {@model}", model);
            var result = await _preOpbyInsuranceandCareplanService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
    }
}
