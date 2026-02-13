using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.User;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : NaavaControllerBase
    {
        private readonly IUserService _User;
        public UserController(IUserService User)
        {
            _User = User;
        }

        [HttpGet("GetByContext")]
        public async Task<IActionResult> GetByContext()
        {
            var result = await _User.GetUserByContext();
            return Ok(result.APIResponse);
        }

        [AllowAnonymous]
        [HttpPost("Get")]
        public async Task<IActionResult> Get([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of User");
            var result = await _User.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [AllowAnonymous]
        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] UserRequest model)
        {
            Log.Information("Create User {@model}", model);
            var result = await _User.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] UpdateUserRequest model)
        {
            Log.Information("Update User {@model}", model);
            var result = await _User.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            Log.Information("Delete User with id {@id}", id);
            var result = await _User.DeleteAsync(id);
            return Ok(result);
        }

        [HttpPost("VerifyAsync")]
        public async Task<IActionResult> VerifyAsync(string userName, string password)
        {
            Log.Information("Verify User {@userName,@password}", userName, password);
            var result = await _User.VerifyAsync(userName, password);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("CheckEmail")]
        public IActionResult CheckEmail([FromBody] CheckExistingUserRequest model)
        {
            Log.Information("Check for User with email {@model}", model);
            var result = _User.CheckUser(model);
            return Ok(result.APIResponse);
        }
        [AllowAnonymous]
        [HttpGet("GetProfileImage")]
        public async Task<IActionResult> GetAsync(Guid Id)
        {
            var result = await _User.DownloadFileAsync(Id);
            return Ok(result);
        }

        [HttpPost("UpdateProfileImage")]
        public async Task<IActionResult> UpdateProfile([FromForm] UpdateUserProfile profile)
        {
            Log.Information("Update User {@model}", profile);
            var result = await _User.UpdateProfileAsync(profile);
            return Ok(result);
        }

    }
}
