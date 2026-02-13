using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.State;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StateController : NaavaControllerBase
    {
        private readonly IStateService _stateService;
        public StateController(IStateService stateService)
        {
            _stateService = stateService;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of State {@Get}", filterCondition);
            var result = await _stateService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] StateRequest model)
        {
            Log.Information("Creating new State {@model}", model);
            var result = await _stateService.CreateAsync(model);
            return Ok(result.APIResponse);
        }
    }
}
