using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.GoalForRole;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GoalForRolesController : NaavaControllerBase
    {
        private readonly IGoalForRoleService _goalForRoleService;
        public GoalForRolesController(IGoalForRoleService goalForRoleService)
        {
            _goalForRoleService = goalForRoleService;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of GoalForRoles");
            var result = await _goalForRoleService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] GoalsForRoleRequest model)
        {
            Log.Information("Create GoalForRoles {@model}", model);
            var result = await _goalForRoleService.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] GoalsForRoleRequest model)
        {
            Log.Information("Update GoalForRoles {@model}", model);
            var result = await _goalForRoleService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete GoalForRoles with id {@id}", id);
            var result = await _goalForRoleService.DeleteAsync(id);
            return Ok(result);
        }
    }
}
