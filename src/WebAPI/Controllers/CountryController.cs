using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.Country;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : NaavaControllerBase
    {
        private readonly ICountryService _countryService;

        public CountryController(ICountryService countryService)
        {
            _countryService = countryService;
        }

        [HttpGet("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition)
        {
            Log.Information("List of country");
            var result = await _countryService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateAsync(CountryRequest model)
        {
            Log.Information("Creating new Country {@model}", model);
            var result = await _countryService.CreateAsync(model);
            return Ok(result.APIResponse);
        }
    }
}
