using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.PreOpActivity;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PreOpActivityController : NaavaControllerBase
    {
        private readonly IPreOpActivityService _preOpActivityService;
        public PreOpActivityController(IPreOpActivityService preOpActivityService)
        {
            _preOpActivityService = preOpActivityService;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of PreOpActivity");
            var result = await _preOpActivityService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] PreOpActivityRequest model)
        {
            Log.Information("Create PreOpActivity {@model}", model);
            var result = await _preOpActivityService.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] PreOpActivityRequest model)
        {
            Log.Information("Update PreOpActivity {@model}", model);
            var result = await _preOpActivityService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete PreOpActivity with id {@id}", id);
            var result = await _preOpActivityService.DeleteAsync(id);
            return Ok(result);
        }
    }
}
