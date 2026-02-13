using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.UserPipeline;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserPipelinesController : NaavaControllerBase
    {
        private readonly IUserPipelineSevice _userPipeline;
        public UserPipelinesController(IUserPipelineSevice userPipeline)
        {
            _userPipeline = userPipeline;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of UserPipelines");
            var result = await _userPipeline.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] UserPipelineRequest model)
        {
            Log.Information("Assign pipiline to USer{@model}", model);
            var result = await _userPipeline.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] UserPipelineRequest model)
        {
            Log.Information("Update pipeline{@model}", model);
            var result = await _userPipeline.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("LeadAgingReport")]
        public async Task<IActionResult> GetLeadAgingReportAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of UserPipelines");
            var result = await _userPipeline.GetLeadAgingReportAsync(filterCondition);
            return Ok(result.APIResponse);
        }
        [HttpPost("CreateOrUpdateUserpipeline")]
        public async Task<IActionResult> UpsertAsync([FromBody] UserPipelineRequest model)
        {
            Log.Information("Create Or Update UserPipeline");
            var result = await _userPipeline.UpsertAsync(model);
            return Ok(result.APIResponse);
        }
    }
}
