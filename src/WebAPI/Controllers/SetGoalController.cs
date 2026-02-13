using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.SetGoal;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SetGoalController : NaavaControllerBase
    {
        private readonly ISetGoalService _Service;
        public SetGoalController(ISetGoalService service)
        {
            _Service = service;

        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Goals");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] SetGoalRequest model)
        {
            Log.Information("Creating new SetGoal for Employee{@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] SetGoalRequest model)
        {
            Log.Information("Update SetGoal{@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFrequencyAsync(string id)
        {
            //if (!int.TryParse(id, out Guid userId))
            //{
            //    return BadRequest("Invalid ID format"); // Return 400 Bad Request if the ID is not a valid integer
            //}

            Log.Information("List of Goals");
            var result = await _Service.FequencyWiselistAsync(id);
            return Ok(result.APIResponse);
        }


    }
}
