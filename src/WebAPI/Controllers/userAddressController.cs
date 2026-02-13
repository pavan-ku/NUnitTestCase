using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.UserAddress;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class userAddressController : NaavaControllerBase
    {
        public readonly IUserAddressService _userAddressService;

        public userAddressController(IUserAddressService userAddressService)
        {
            _userAddressService = userAddressService;
        }

        [HttpPost("Get")]

        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition)
        {
            Log.Information("List of UserAddress");
            var result = await _userAddressService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] UserAddressRequest model)
        {
            Log.Information("Update UserAddress {@model}", model);
            var result = await _userAddressService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] UserAddressRequest model)
        {
            Log.Information("Create UserAddress {@model}", model);
            var result = await _userAddressService.CreateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int addressId)
        {
            Log.Information("Delete the UserAddress {@id}", addressId);
            var result = await _userAddressService.DeleteAsync(addressId);
            return Ok(result);
        }
    }
}
