using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.MedicalDetails;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalDetailsController : NaavaControllerBase
    {
        private readonly IMedicalDetailsService _Service;
        public MedicalDetailsController(IMedicalDetailsService Service)
        {

            _Service = Service;
        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of MedicalDetails");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] MedicalDetailsRequest model)
        {
            Log.Information("Creating new MedicalDetails{@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] MedicalDetailsRequest model)
        {
            Log.Information("Updating new MedicalDetails{@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete MedicalDetails with id {@id}", id);
            var result = await _Service.DeleteAsync(id);
            return Ok(result);
        }
    }
}

