using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.UserThemePreference;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserThemePreferenceController : NaavaControllerBase
    {
        private readonly IUserPreferanceService _Service;
        public UserThemePreferenceController(IUserPreferanceService Service)
        {
            _Service = Service;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of UserThemePreference");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] UserThemePreferenceRequest model)
        {
            Log.Information("Create UserThemePreferance {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] UserThemePreferenceRequest model)
        {
            Log.Information("Update UserThemePreferance {@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete UserThemePreferance with id {@id}", id);
            var survey = await _Service.DeleteAsync(id);
            return Ok(survey);
        }
    }
}
