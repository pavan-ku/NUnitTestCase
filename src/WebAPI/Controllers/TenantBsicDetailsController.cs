using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.TenantBasicDetails;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TenantBsicDetailsController : NaavaControllerBase
    {
        private readonly ITenantBasicDetailService _Service;
        public TenantBsicDetailsController(ITenantBasicDetailService Service)
        {
            _Service = Service;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of TenantBasicDetails");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] TenantBasicDetailsRequest model)
        {
            Log.Information("Create TenantBasicDetails {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] TenantBasicDetailsRequest model)
        {
            Log.Information("Update TenantBasicDetails {@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

    }
}
