using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.Role;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoleController : NaavaControllerBase
    {
        private readonly IRoleService _Role;
        public RoleController(IRoleService Role)
        {
            _Role = Role;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> Get([FromBody] FilterCondition? filterCondition = null)
        {
            var result = await _Role.GetAsync(filterCondition);
            return Ok(result?.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] RoleRequest model)
        {
            Log.Information("Create Role {@model}", model);
            var result = await _Role.CreateAsync(model);
            return Ok(result?.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] RoleRequest model)
        {
            Log.Information("Update Role {@model}", model);
            var result = await _Role.UpdateAsync(model);
            return Ok(result?.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            Log.Information("Delete Role with id {@id}", id);
            var result = await _Role.DeleteAsync(id);
            return Ok(result);
        }


    }
}
