using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.InitiateTraining;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InitiateTrainingController : NaavaControllerBase
    {
        private readonly IInitiateTrainingService _Service;
        public InitiateTrainingController(IInitiateTrainingService service)
        {
            _Service = service;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of InitiateTraining");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] InitiateTrainingRequest model)
        {
            Log.Information("Initiating Training for Employee {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] InitiateTrainingRequest model)
        {
            Log.Information("Update InitiateTraining {@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
    }
}
