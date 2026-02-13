using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.Authenticate;
using Naava.Application.DTO.Login;
using Naava.Application.DTO.RegistrationOTP;
using Naava.Application.Interfaces;
using Naava.WebAPI.Controllers.BaseController;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class AuthenticateController : NaavaControllerBase
    {
        private readonly IAuthenticateService _loginService;
        public AuthenticateController(IAuthenticateService loginService)
        {
            _loginService = loginService;
        }
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Authenticate(LoginUser loginUser)
        {
            var token = await _loginService.Login(loginUser);
            return Ok(token.APIResponse);
        }

        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest model)
        {
            var result = await _loginService.ChangePassword(model);
            return Ok(result.APIResponse);
        }

        [AllowAnonymous]
        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword(OTPRequest model)
        {
            var result = await _loginService.ForgotPassword(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("SetPassword")]
        public async Task<IActionResult> SetPassword(SetPasswordRequest model)
        {
            var result = await _loginService.SetPassword(model);
            return Ok(result.APIResponse);
        }

    }
}
