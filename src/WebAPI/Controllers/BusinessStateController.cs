using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.BusinessStates;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusinessStateController : NaavaControllerBase
    {
        private readonly IBusinessStateService _businessStateService;
        public BusinessStateController(IBusinessStateService stateService)
        {
            _businessStateService = stateService;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of BusinessStates");
            var result = await _businessStateService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] BusinessStatesRequest model)
        {
            Log.Information("Create BusinessStates {@model}", model);
            var result = await _businessStateService.CreateAsync(model);
            return Ok(result.APIResponse);
        }
    }
}
