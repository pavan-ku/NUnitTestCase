using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.CarePlan;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace naava.webAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarePlanController : NaavaControllerBase
    {
        private readonly ICarePlanService _carePlanService;
        private IWebHostEnvironment _webHostingEnvironment;

        public CarePlanController(ICarePlanService carePlanService, IWebHostEnvironment webHostingEnvironment)
        {
            _carePlanService = carePlanService;
            _webHostingEnvironment = webHostingEnvironment;

        }

        [HttpPost("getAllCarePlan")]
        public async Task<IActionResult> GetByCategoryAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of CreateSurvey");
            var survey = await _carePlanService.GetAsync(filterCondition);
            return Ok(survey.APIResponse);
        }



        [HttpPost("createCarePlan")]
        public async Task<IActionResult> CreateSurveyAsync(CarePlanRequest model)
        {
            Log.Information("Create CreateSurvey {@model}", model);
            var survey = await _carePlanService.CreateAsync(model);
            return Ok(survey.APIResponse);
        }

        [HttpPut("updateCarePlan")]
        public async Task<IActionResult> UpdateSurveyAsync(CarePlanRequest model)
        {
            Log.Information("Update CreateSurvey {@model}", model);
            var survey = await _carePlanService.UpdateAsync(model);
            return Ok(survey.APIResponse);
        }
        [HttpDelete("deleteCarePlan")]
        public async Task<IActionResult> DeleteSurveyAsync(int id)
        {
            Log.Information("Delete CreateSurvey with id {@id}", id);
            var survey = await _carePlanService.DeleteAsync(id);
            return Ok(survey);
        }
    }
}
