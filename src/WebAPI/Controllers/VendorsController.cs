using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.Vendors;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorsController : NaavaControllerBase
    {
        private readonly IVendorsService _Service;
        public VendorsController(IVendorsService Service)
        {
            _Service = Service;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Vendors");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] VendorsRequest model)
        {
            Log.Information("Create Vendors {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] VendorsRequest model)
        {
            Log.Information("Update Vendors {@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete Vendors with id {@id}", id);
            var result = await _Service.DeleteAsync(id);
            return Ok(result);
        }
    }
}
