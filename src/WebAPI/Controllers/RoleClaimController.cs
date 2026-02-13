using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.RoleClaim;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoleClaimController : NaavaControllerBase
    {
        private readonly IRoleClaimService _RoleClaim;
        public RoleClaimController(IRoleClaimService RoleClaim)
        {
            _RoleClaim = RoleClaim;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> Get([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of RoleClaim");
            var result = await _RoleClaim.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] RoleClaimRequest model)
        {
            Log.Information("Create RoleClaim {@model}", model);
            var result = await _RoleClaim.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] RoleClaimRequest model)
        {
            Log.Information("Update RoleClaim {@model}", model);
            var result = await _RoleClaim.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            Log.Information("Delete RoleClaim with id {@id}", id);
            var result = await _RoleClaim.DeleteAsync(id);
            return Ok(result);
        }


    }
}
