using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.CareSchedule;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CareScheduleController : NaavaControllerBase
    {
        private readonly ICareScheduleService _Service;
        public CareScheduleController(ICareScheduleService Service)
        {
            _Service = Service;

        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of CareSchedule");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] CareScheduleRequest[] model)
        {
            Log.Information("Creating new CareSchedule{@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("UpSert")]
        public async Task<IActionResult> UpsertAsync([FromBody] CareScheduleRequest[] models)
        {
            Log.Information("Creating or Careschedule");
            var result = await _Service.UpsertAsync(models);
            return Ok(result.APIResponse);
        }
    }
}
