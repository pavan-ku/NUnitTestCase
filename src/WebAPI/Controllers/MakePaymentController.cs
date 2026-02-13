using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.MakePayment;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MakePaymentController : NaavaControllerBase
    {
        private readonly IMakePaymentService _Service;
        public MakePaymentController(IMakePaymentService service)
        {
            _Service = service;

        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of MakePayment");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] MakePaymentRequest model)
        {
            Log.Information("Creating new MakePayment{@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] MakePaymentRequest model)
        {
            Log.Information("Update MakePayment{@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Deleting the MakePayment with id {@id}", id);
            var result = await _Service.DeleteAsync(id);
            return Ok(result);
        }
    }
}
