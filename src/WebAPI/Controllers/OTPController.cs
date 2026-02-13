using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.RegistrationOTP;
using Naava.Application.Interfaces;
using Naava.WebAPI.Controllers.BaseController;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OTPController : NaavaControllerBase
    {
        private readonly IRegistrationOTPService _registrationOTPService;
        public OTPController(IRegistrationOTPService registrationOTPService)
        {

            _registrationOTPService = registrationOTPService;

        }
        [AllowAnonymous]
        [HttpPost("SendOTP")]
        public async Task<IActionResult> SendOtpAsync([FromBody] OTPRequest model)
        {
            //string message = "Otp Generated";
            var result = await _registrationOTPService.SendOTPAsync(model);
            return Ok(result.APIResponse);
        }

        [AllowAnonymous]
        [HttpPost("VerifyOTP")]
        public IActionResult VerifyOtpAsync([FromBody] VerifyOTPRequest model)
        {
            var result = _registrationOTPService.VerifyOTP(model);
            return Ok(result.APIResponse);
        }
    }
}
