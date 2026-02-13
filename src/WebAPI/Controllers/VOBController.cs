using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.VOB;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VOBController : NaavaControllerBase
    {
        private readonly IVOBService _Service;

        public VOBController(IVOBService service)
        {
            _Service = service;
        }

        [HttpPost("getAllVOB")]
        public async Task<IActionResult> GetByCategoryAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of VOB");
            var vOB = await _Service.GetAsync(filterCondition);
            return Ok(vOB.APIResponse);
        }

        [HttpPost("createVOB")]
        public async Task<IActionResult> CreateVOBAsync([FromForm] VOBRequest model)
        {
            Log.Information("Create VOB {@model}", model);
            var vOB = await _Service.CreateAsync(model);
            return Ok(vOB.APIResponse);
        }

        [HttpPut("updateVOB")]
        public async Task<IActionResult> UpdateVOBAsync([FromForm] VOBRequest model)
        {
            Log.Information("Update VOB {@model}", model);
            var vOB = await _Service.UpdateAsync(model);
            return Ok(vOB.APIResponse);
        }
        [HttpPost("UpsertVOB")]
        public async Task<IActionResult> UpsertAsync([FromForm] VOBRequest model)
        {
            Log.Information("Creating or updating Vob");
            var result = await _Service.UpsertAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPut("deleteVOB")]
        public async Task<IActionResult> DeleteVOBAsync(int id)
        {
            Log.Information("Delete VOB with id {@id}", id);
            var vOB = await _Service.DeleteAsync(id);
            return Ok(vOB);
        }
    }
}
