using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.UserIntake;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserIntakeController : NaavaControllerBase
    {
        private readonly IUserIntakeService _userIntake;
        public UserIntakeController(IUserIntakeService userIntake)
        {
            _userIntake = userIntake;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of VoluntaryCalls");
            var result = await _userIntake.GetAsync(filterCondition);
            return Ok(result?.APIResponse);
        }
        [AllowAnonymous]
        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] UserIntakeRequest model)
        {
            Log.Information("Create VoluntaryCalls {@model}", model);
            var result = await _userIntake.CreateAsync(model);
            return Ok(result?.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] UserIntakeRequest model)
        {
            Log.Information("Update UserIntake {@model}", model);
            var result = await _userIntake.UpdateAsync(model);
            return Ok(result?.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete UserIntake with id {@id}", id);
            var result = await _userIntake.DeleteAsync(id);
            return Ok(result);
        }
        [HttpPost("GetReferrersList")]
        public async Task<IActionResult> GetReferrersAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Referrers");
            var result = await _userIntake.GetReferrersAsync(filterCondition);
            return Ok(result?.APIResponse);
        }
    }
}
