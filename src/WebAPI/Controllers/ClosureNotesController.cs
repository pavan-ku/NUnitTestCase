using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.ClosureNotes;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClosureNotesController : NaavaControllerBase
    {

        private readonly IClosureNotesService _Service;
        public ClosureNotesController(IClosureNotesService Service)
        {
            _Service = Service;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Closure Notes");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] ClosureNotesRequest[] models)
        {

            Log.Information("Creating new Closure Notes{@model}", models);
            var result = await _Service.CreateAsync(models);
            return Ok(result.APIResponse);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateAsync([FromBody] ClosureNotesRequest model)
        {
            Log.Information("Updating the ClosureNote{@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
    }
}
