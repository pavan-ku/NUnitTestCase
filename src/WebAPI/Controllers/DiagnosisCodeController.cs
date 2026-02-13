using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.Diagnosis;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiagnosisCodeController : NaavaControllerBase
    {
        private readonly IDiagnosisCodeService _diagnosiscodeService;
        public DiagnosisCodeController(IDiagnosisCodeService Diagnosiscodeservice)
        {
            _diagnosiscodeService = Diagnosiscodeservice;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of DiagnosisCode");
            var result = await _diagnosiscodeService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] DiagnosisCodeRequest model)
        {
            Log.Information("Create DiagnosisCode {@model}", model);
            var result = await _diagnosiscodeService.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] DiagnosisCodeRequest model)
        {
            Log.Information("Update DiagnosisCode {@model}", model);
            var result = await _diagnosiscodeService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete DiagnosisCode {@id}", id);
            var result = await _diagnosiscodeService.DeleteAsync(id);
            return Ok(result);
        }
    }
}
