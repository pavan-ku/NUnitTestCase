using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.Modules;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModulesController : NaavaControllerBase
    {
        private readonly IModulesService _Service;
        public ModulesController(IModulesService service)
        {
            _Service = service;

        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Modules");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] ModulesRequest model)
        {
            Log.Information("Creating new Modules{@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }
    }
}
