using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.TenantPaymentNEmailDetails;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TenantPaymentNEmailDetailsController : NaavaControllerBase
    {
        private readonly ITenantPaymentNEmailDetailsService _tDetailsService;
        public TenantPaymentNEmailDetailsController(ITenantPaymentNEmailDetailsService tenantPaymentNEmailDetailsService)
        {
            _tDetailsService = tenantPaymentNEmailDetailsService;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {

            Log.Information("List of TenantPaymentNEmailDetails");
            var result = await _tDetailsService.GetAsync(filterCondition);
            return Ok(result?.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] TenantPaymentNEmailDetailsRequest model)
        {
            Log.Information("Create TenantPaymentNEmailDetails {@model}", model);
            var result = await _tDetailsService.CreateAsync(model);
            return Ok(result?.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] TenantPaymentNEmailDetailsRequest model)
        {
            Log.Information("Update TenantPaymentNEmailDetails {@model}", model);
            var result = await _tDetailsService.UpdateAsync(model);
            return Ok(result?.APIResponse);
        }
        [HttpPost("Upsert")]
        public async Task<IActionResult> UpsertAsync([FromBody] TenantPaymentNEmailDetailsRequest model)
        {
            Log.Information("Update TenantPaymentNEmailDetails {@model}", model);
            var result = await _tDetailsService.UpsertAsync(model);
            return Ok(result?.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete TenantPaymentNEmailDetails with id {@id}", id);
            var result = await _tDetailsService.DeleteAsync(id);
            return Ok(result);
        }

    }
}
