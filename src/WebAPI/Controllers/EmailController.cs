using Microsoft.AspNetCore.Mvc;
using Naava.Infrastructure.DTO.Email;
using Naava.Infrastructure.Interfaces;
using Naava.WebAPI.Controllers.BaseController;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : NaavaControllerBase
    {
        private readonly IEmailService _emailService;

        public EmailController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost("send-mail")]
        public async Task<IActionResult> RegisterUser(EmailRequest model)
        {
            var result = await _emailService.SendEmailAsync(model, null);
            return Ok(result);
        }



    }
}
