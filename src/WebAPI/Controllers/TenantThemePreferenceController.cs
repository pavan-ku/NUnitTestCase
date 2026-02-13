using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.TenantThemePreference;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TenantThemePreferenceController : NaavaControllerBase
    {
        private readonly ITenantThemePreferenceService _Service;
        public TenantThemePreferenceController(ITenantThemePreferenceService Service)
        {
            _Service = Service;
        }

        [AllowAnonymous]
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of TenantThemePreference");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result?.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] TenantThemePreferenceRequest model)
        {
            Log.Information("Create TenantThemePreference {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result?.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] TenantThemePreferenceRequest model)
        {
            Log.Information("Update TenantThemePreference {@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result?.APIResponse);
        }
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteSurveyAsync(int id)
        {
            Log.Information("Delete TenantThemePreference {@id}", id);
            var survey = await _Service.DeleteAsync(id);
            return Ok(survey);
        }
    }
}
