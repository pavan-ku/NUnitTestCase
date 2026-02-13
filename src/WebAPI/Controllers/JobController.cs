using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.Job;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobController : NaavaControllerBase
    {
        private readonly IJobService _Service;
        public JobController(IJobService service)
        {
            _Service = service;

        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Jobs");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result?.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] JobRequest model)
        {
            Log.Information("Creating new Job{@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result?.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] JobRequest model)
        {
            Log.Information("Update Job{@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result?.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Deleting the Job with id {@id}", id);
            var result = await _Service.DeleteAsync(id);
            return Ok(result);
        }
    }
}
