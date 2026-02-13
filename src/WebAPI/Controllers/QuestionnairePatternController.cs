using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.QuestionnairePattern;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionnairePatternController : NaavaControllerBase
    {
        private readonly IQuestionnairePatternService _patternService;
        public QuestionnairePatternController(IQuestionnairePatternService patternService)
        {
            _patternService = patternService;

        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of QuestionnairePattern");
            var result = await _patternService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] QuestionnairePatternRequest model)
        {
            Log.Information("Creating new QuestionnairePattern{@model}", model);
            var result = await _patternService.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] QuestionnairePatternRequest model)
        {
            Log.Information("Update QuestionnairePattern{@model}", model);
            var result = await _patternService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete Questionnairepattern with id {@id}", id);
            var result = await _patternService.DeleteAsync(id);
            return Ok(result);
        }

    }
}
