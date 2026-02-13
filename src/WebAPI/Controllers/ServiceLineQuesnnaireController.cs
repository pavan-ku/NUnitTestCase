using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.ServiceLineQuestionnaire;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceLineQuesnnaireController : NaavaControllerBase
    {
        private readonly IServiceLineQuestionnaireService _serviceQuestionnaire;
        public ServiceLineQuesnnaireController(IServiceLineQuestionnaireService serviceLineQuestionnaireService)
        {
            _serviceQuestionnaire = serviceLineQuestionnaireService;
        }
        [HttpPost("GetServiceLineQuestionnaires")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            var result = await _serviceQuestionnaire.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("ServiceLineQuestionnaire")]
        public async Task<IActionResult> UserQuestionnaire(ServiceLineQuestionRequest model)
        {
            Log.Information("Service Line Questionnaire");
            var result = await _serviceQuestionnaire.CreateAsync(model);
            return Ok(result.APIResponse);
        }
    }
}
