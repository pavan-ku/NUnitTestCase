using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.InvoicePayment;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicePaymentController : NaavaControllerBase
    {
        private readonly IInvoicePaymentService _invoicePaymentService;
        public InvoicePaymentController(IInvoicePaymentService invoicePaymentService)
        {
            _invoicePaymentService = invoicePaymentService;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of InvoicePayment");
            var result = await _invoicePaymentService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] InvoicePaymentRequest model)
        {
            Log.Information("Create InvoicePayment {@model}", model);
            var result = await _invoicePaymentService.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] InvoicePaymentRequest model)
        {
            Log.Information("Update InvoicePayment {@model}", model);
            var result = await _invoicePaymentService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete InvoicePayment with id {@id}", id);
            var result = await _invoicePaymentService.DeleteAsync(id);
            return Ok(result);
        }
    }
}
