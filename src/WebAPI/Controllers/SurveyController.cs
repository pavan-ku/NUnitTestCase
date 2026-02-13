using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.Survey;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace naava.webAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SurveyController : NaavaControllerBase
    {
        private readonly ISurveyService _surveyService;
        private IWebHostEnvironment _webHostingEnvironment;

        public SurveyController(ISurveyService survey, IWebHostEnvironment webHostingEnvironment)
        {
            _surveyService = survey;
            _webHostingEnvironment = webHostingEnvironment;
        }

        [HttpPost("getAllSurvey")]
        public async Task<IActionResult> Get([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Survey");
            var survey = await _surveyService.GetAsync(filterCondition);
            return Ok(survey.APIResponse);
        }

        [HttpPost("createSurvey")]
        public async Task<IActionResult> CreateSurveyAsync(SurveyRequest model)
        {
            Log.Information("Creating new Survey {@model}", model);
            var survey = await _surveyService.CreateAsync(model);
            return Ok(survey.APIResponse);
        }

        [HttpPut("updateSurvey")]
        public async Task<IActionResult> UpdateSurveyAsync(SurveyRequest model)
        {
            Log.Information("Updating Survey {@model}", model);
            var survey = await _surveyService.UpdateAsync(model);
            return Ok(survey.APIResponse);
        }
        [HttpDelete("deleteSurvey")]
        public async Task<IActionResult> DeleteSurveyAsync(int id)
        {
            Log.Information("Deleting the Survey with id {@id}", id);
            var survey = await _surveyService.DeleteAsync(id);
            return Ok(survey);
        }
    }
}
