using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.PerformanceNotes;
using Naava.Application.Interfaces;
using Naava.Common;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PerformanceNotesController : ControllerBase
    {
        private readonly IPerformanceNotesService _Service;
        public PerformanceNotesController(IPerformanceNotesService service)
        {
            _Service = service;

        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Notes");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] PerformanceNotesRequest model)
        {
            Log.Information("Creating Note{@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }
    }
}
