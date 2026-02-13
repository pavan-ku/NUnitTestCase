using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.PredefinedQuestionnaire;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class predefinedQuesnnaireController : NaavaControllerBase
    {
        private readonly IPredefinedQuestionnaireService _Service;
        public predefinedQuesnnaireController(IPredefinedQuestionnaireService service)
        {
            _Service = service;

        }

        [AllowAnonymous]
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of  Available Questionnaire");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result?.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] PredefinedQuesnnaireRequest model)
        {
            Log.Information("Creating new predefined Questionnaire{@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result?.APIResponse);
        }

    }
}
