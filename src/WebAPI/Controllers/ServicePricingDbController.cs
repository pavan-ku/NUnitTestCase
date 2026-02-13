using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.ServicePricingDB;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicePricingDbController : NaavaControllerBase
    {
        private readonly IServicePricingDbService _Service;
        public ServicePricingDbController(IServicePricingDbService Service)
        {
            _Service = Service;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of ServicePricingDb {@Get}", filterCondition);
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] ServicePricingDbRequest model)
        {
            Log.Information("Creating new ServicePricingDb {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] ServicePricingDbRequest model)
        {
            Log.Information("Updating ServicePricingDb {@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete ServicePricingDb with id {@id}", id);
            var result = await _Service.DeleteAsync(id);
            return Ok(result);
        }
    }
}
