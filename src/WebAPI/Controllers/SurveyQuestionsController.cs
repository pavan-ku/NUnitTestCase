using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.SurveyQuestions;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SurveyQuestionsController : NaavaControllerBase
    {
        private readonly ISurveyQuestionsService _surveyQuestionsService;
        private IWebHostEnvironment _webHostingEnvironment;

        public SurveyQuestionsController(ISurveyQuestionsService surveyQuestions, IWebHostEnvironment webHostingEnvironment)
        {
            _surveyQuestionsService = surveyQuestions;
            _webHostingEnvironment = webHostingEnvironment;
        }

        [HttpPost("getAllSurveyQuestion")]
        public async Task<IActionResult> GetByAsync([FromBody] FilterCondition? filterCondition = null)
        {
            var answers = await _surveyQuestionsService.GetAsync(filterCondition);
            return Ok(answers.APIResponse);
        }

        [HttpPost("CreateSurveyQuestion")]
        public async Task<IActionResult> CreateAsync([FromBody] SurveyQuestionsRequest[] models)
        {
            Log.Information("Creating new Survey Question{@model}", models);
            var surveyQuestions = await _surveyQuestionsService.CreateAsync(models);
            return Ok(surveyQuestions.APIResponse);
        }

        [HttpPost("updateSurveyQuestion")]
        public async Task<IActionResult> UpdateAsync([FromBody] SurveyQuestionsRequest[] models)
        {

            Log.Information("Updating Survey Question{@model}", models);
            var surveyQuestions = await _surveyQuestionsService.UpdateAsync(models);
            return Ok(surveyQuestions.APIResponse);
        }

        [HttpDelete("deleteSurveyQuestion")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Deleting Survey Question with id {@model}", id);
            var surveyQuestions = await _surveyQuestionsService.DeleteAsync(id);
            return Ok(surveyQuestions);
        }
    }
}
