using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.PatientLeadNurturing;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientLeadNurturingController : NaavaControllerBase
    {
        private readonly IPatientLeadNurturingService _leadNurturingService;
        public PatientLeadNurturingController(IPatientLeadNurturingService leadNurturingService)
        {
            _leadNurturingService = leadNurturingService;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of LeadNurturing");
            var result = await _leadNurturingService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }
        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] PatientLeadNurturingRequest model)
        {
            Log.Information("Create LeadNurturing {@model}", model);
            var result = await _leadNurturingService.CreateAsync(model);
            return Ok(result.APIResponse);
        }


        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync(PatientLeadNurturingRequest model)
        {
            Log.Information("Update LeadNurturing {@model}", model);
            var result = await _leadNurturingService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete LeadNurturing with id {@id}", id);
            var result = await _leadNurturingService.DeleteAsync(id);
            return Ok(result);
        }
    }
}
