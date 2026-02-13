using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.UserClaim;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserClaimController : NaavaControllerBase
    {
        private readonly IUserClaimService _UserClaim;
        public UserClaimController(IUserClaimService UserClaim)
        {
            _UserClaim = UserClaim;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> Get([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of UserClaim");
            var result = await _UserClaim.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] UserClaimRequest model)
        {
            Log.Information("Create UserClaim {@model}", model);
            var result = await _UserClaim.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] UserClaimRequest model)
        {
            Log.Information("Update UserClaim {@model}", model);
            var result = await _UserClaim.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            Log.Information("Delete UserClaim with id {@id}", id);
            var result = await _UserClaim.DeleteAsync(id);
            return Ok(result);
        }


    }
}
