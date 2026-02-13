using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.MedicalService;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalServiceController : NaavaControllerBase
    {
        private readonly IMedicalService _Service;
        public MedicalServiceController(IMedicalService Service)
        {
            _Service = Service;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of MedicalService");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] MedicalServiceRequest model)
        {
            Log.Information("Create MedicalService {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] MedicalServiceRequest model)
        {
            Log.Information("Update MedicalService {@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

        //[HttpPost("Delete")]
        //public async Task<IActionResult> DeleteAsync(int id)
        //{
        //    var result = await _Service.DeleteAsync(id);
        //    return Ok(result);
        //}

    }
}
