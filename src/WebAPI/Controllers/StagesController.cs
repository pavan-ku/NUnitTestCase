using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.Stages;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StagesController : NaavaControllerBase
    {

        private readonly IStagesService _Service;
        public StagesController(IStagesService service)
        {
            _Service = service;

        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of stage");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] StageRequest model)
        {
            Log.Information("Creating new Stage{@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] StageRequest model)
        {
            Log.Information("Update stage{@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

    }
}
