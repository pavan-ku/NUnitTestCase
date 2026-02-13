using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.ReceivePayment;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReceivePaymentController : NaavaControllerBase
    {
        private readonly IReceivePaymentService _Service;
        public ReceivePaymentController(IReceivePaymentService Service)
        {
            _Service = Service;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of  Receive Payment {@List}", filterCondition);
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result?.APIResponse);
        }


        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] ReceivedPaymentRequest model)
        {
            Log.Information("Updating Receive Payment {@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result?.APIResponse);
        }
        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] ReceivedPaymentRequest[] model)
        {
            Log.Information("Creating new Receive Payment {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result?.APIResponse);
        }
    }
}
