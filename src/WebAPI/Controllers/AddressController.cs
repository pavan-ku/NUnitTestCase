using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.Address;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressController : NaavaControllerBase
    {
        private readonly IAddressService _addressService;
        public AddressController(IAddressService addressService)
        {
            _addressService = addressService;

        }

        [AllowAnonymous]
        [HttpGet("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition)
        {
            Log.Information("List of Address");
            var result = await _addressService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] AddressRequest[] model)
        {
            Log.Information("Update Address {@model}", model);
            var result = await _addressService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] AddressRequest[] model)
        {
            Log.Information("Create Address {@model}", model);
            var result = await _addressService.CreateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete the Address {@id}", id);
            var result = await _addressService.DeleteAsync(id);
            return Ok(result);
        }
    }
}
