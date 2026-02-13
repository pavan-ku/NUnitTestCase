using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.AzureFunction;
using Naava.Application.DTO.PatientLeadStatus;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientLeadStatusController : NaavaControllerBase
    {
        private readonly IPatientLeadStatusService _service;
        public PatientLeadStatusController(IPatientLeadStatusService service)
        {

            _service = service;
        }
        [HttpPost("Upsert")]
        public async Task<IActionResult> UpsertAsync([FromBody] PatientLeadStatusRequest model)
        {
            Log.Information("Creating or updating Lead Status");
            var result = await _service.UpsertAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of lead Status");
            var result = await _service.GetAsync(filterCondition);
            return Ok(result?.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Deleting the Patinet Lead with id {@id}", id);
            var result = await _service.DeleteAsync(id);
            return Ok(result);
        }

        [HttpPost("LeadNurturing")]
        public async Task LeadNurturing(TenantIdRequest tenantIdRequest)
        {
            Log.Information("Checking Lead Status");
            await _service.LeadNurturing(tenantIdRequest);
        }
    }
}
