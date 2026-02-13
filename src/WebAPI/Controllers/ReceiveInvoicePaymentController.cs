using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.ReceiveInvoicePayment;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReceiveInvoicePaymentController : NaavaControllerBase
    {
        private readonly IReceiveInvoicePaymentService _Service;
        public ReceiveInvoicePaymentController(IReceiveInvoicePaymentService Service)
        {
            _Service = Service;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of  Receive Invoice Payment {@List}", filterCondition);
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] ReceiveInvoicePaymentRequest model)
        {
            Log.Information("Creating new Receive Invoice Payment {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }


    }
}
