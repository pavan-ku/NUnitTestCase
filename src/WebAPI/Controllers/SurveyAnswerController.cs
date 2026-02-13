using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.SurveyAnswer;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SurveyAnswerController : NaavaControllerBase
    {
        private readonly ISurveyAnswerService _surveyAnswerService;
        private IWebHostEnvironment _webHostingEnvironment;

        public SurveyAnswerController(ISurveyAnswerService surveyAnswer, IWebHostEnvironment webHostingEnvironment)
        {
            _surveyAnswerService = surveyAnswer;
            _webHostingEnvironment = webHostingEnvironment;
        }

        [HttpPost("getAllSurveyAnswer")]
        public async Task<IActionResult> GetByAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("get All Survey Answer List");
            var answers = await _surveyAnswerService.GetAsync(filterCondition);
            return Ok(answers.APIResponse);
        }

        [HttpPost("CreateSurveyAnswer")]
        public async Task<IActionResult> CreateAsync([FromBody] SurveyAnswerRequest[] models)
        {

            Log.Information("Creating new Survey Answer{@model}", models);
            var result = await _surveyAnswerService.CreateAsync(models);
            return Ok(result.APIResponse);
        }


        [HttpDelete("deleteSurveyAnswer")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Deleting Survey Answer with id {@id}", id);
            var surveyAnswers = await _surveyAnswerService.DeleteAsync(id);
            return Ok(surveyAnswers);
        }
    }
}
