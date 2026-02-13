using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.Holiday;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HolidayController : NaavaControllerBase
    {
        private readonly IHolidayService _Service;
        public HolidayController(IHolidayService Service)
        {
            _Service = Service;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Holiday");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] HolidayRequest model)
        {
            Log.Information("Creating new Holiday manualy{@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] HolidayRequest model)
        {
            Log.Information("Update Holiday{@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Deleting the holiday with id {@id}", id);
            var result = await _Service.DeleteAsync(id);
            return Ok(result);
        }
        [HttpPost("AutoGenerateHolidays")]
        public async Task<IActionResult> GenerateHoliday(int year)
        {
            Log.Information("Generating FedaralHolidaysof Year{@year}", year);
            var result = await _Service.GetFederalHolidays(year);
            return Ok(result.APIResponse);
        }
    }
}
