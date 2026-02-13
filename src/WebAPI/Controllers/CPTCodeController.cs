using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.CPTCodes;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CPTCodeController : NaavaControllerBase
    {
        private readonly ICPTCodeService _cptcodeService;
        public CPTCodeController(ICPTCodeService CPTCodeservice)
        {
            _cptcodeService = CPTCodeservice;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of CPTCode");
            var result = await _cptcodeService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] CPTCodesRequest model)
        {
            Log.Information("Create CPTCode {@model}", model);
            var result = await _cptcodeService.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] CPTCodesRequest model)
        {
            Log.Information("Update CPTCode {@model}", model);
            var result = await _cptcodeService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete CPTCode with id {@id}", id);
            var result = await _cptcodeService.DeleteAsync(id);
            return Ok(result);
        }

    }
}
