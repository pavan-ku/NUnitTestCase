using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.CancellationCharges;
using Naava.Application.Interfaces;
using Naava.Common;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CancellationChargesController : ControllerBase
    {
        private readonly ICancellationChargesService cancellationChargesService;
        public CancellationChargesController(ICancellationChargesService CancellationChargesService)
        {
            cancellationChargesService = CancellationChargesService;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of CancellationCharges");
            var result = await cancellationChargesService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] CancellationChargesRequest model)
        {
            Log.Information("Create CancellationCharges {@model}", model);
            var result = await cancellationChargesService.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] CancellationChargesRequest model)
        {
            Log.Information("Update CancellationCharges {@model}", model);
            var result = await cancellationChargesService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete CancellationCharges with id {@id}", id);
            var result = await cancellationChargesService.DeleteAsync(id);
            return Ok(result);
        }
    }
}
