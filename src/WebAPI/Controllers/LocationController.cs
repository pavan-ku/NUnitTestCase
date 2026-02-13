using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.AzureFunction;
using Naava.Application.DTO.Location;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : NaavaControllerBase
    {
        private readonly ILocationService _locationService;
        public LocationController(ILocationService LocationService)
        {
            _locationService = LocationService;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Location");
            var result = await _locationService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [AllowAnonymous]
        [HttpPost("GetForVA")]
        public async Task<IActionResult> GetforvaAsync([FromBody] TenantIdRequest model)
        {
            Log.Information("List of Location");
            var result = await _locationService.GetforvaAsync(model);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] LocationRequest model)
        {
            Log.Information("Create Location {@model}", model);
            var result = await _locationService.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] LocationRequest model)
        {
            Log.Information("Update Location {@model}", model);
            var result = await _locationService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete Location with id {@id}", id);
            var result = await _locationService.DeleteAsync(id);
            return Ok(result);
        }

    }
}
