using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.ControlParameter;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace naava.webAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ControlParameterController : NaavaControllerBase
    {
        private readonly IControlParameterService _controlParameterService;
        private IWebHostEnvironment _webHostingEnvironment;

        public ControlParameterController(IControlParameterService controlParameterService, IWebHostEnvironment webHostingEnvironment)
        {
            _controlParameterService = controlParameterService;
            _webHostingEnvironment = webHostingEnvironment;
        }

        [HttpPost("getAllControlParameter")]
        public async Task<IActionResult> GetByCategoryAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of ControlParameter");
            var survey = await _controlParameterService.GetAsync(filterCondition);
            return Ok(survey.APIResponse);
        }

        [HttpPost("createControlParameter")]
        public async Task<IActionResult> CreateSurveyAsync(ControlParameterRequest[] model)
        {
            Log.Information("Create ControlParameter {@model}", model);
            var survey = await _controlParameterService.CreateAsync(model);
            return Ok(survey.APIResponse);
        }

        [HttpPut("updateControlParameter")]
        public async Task<IActionResult> UpdateSurveyAsync(ControlParameterRequest[] model)
        {
            Log.Information("Update ControlParameter {@model}", model);
            var survey = await _controlParameterService.UpdateAsync(model);
            return Ok(survey.APIResponse);
        }
        [HttpDelete("deleteControlParameter")]
        public async Task<IActionResult> DeleteSurveyAsync(int id)
        {
            Log.Information("Delete ControlParameter with id {@id}", id);
            var survey = await _controlParameterService.DeleteAsync(id);
            return Ok(survey);
        }
    }
}
