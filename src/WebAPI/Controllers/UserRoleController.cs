using Microsoft.AspNetCore.Mvc;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserRoleController : NaavaControllerBase
    {
        private readonly IUserRoleService _User;
        public UserRoleController(IUserRoleService User)
        {
            _User = User;

        }
        [HttpPost("Get")]
        public async Task<IActionResult> Get([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of UserRole");
            var result = await _User.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }
    }
}
