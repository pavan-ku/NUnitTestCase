using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.PerformanceReview;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PerformanceReviewController : NaavaControllerBase
    {
        private readonly IPerformanceReviewService _Service;
        public PerformanceReviewController(IPerformanceReviewService service)
        {
            _Service = service;

        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Reviews");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] PerformanceReviewRequest model)
        {
            Log.Information("Creating new Review for Employee{@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }
    }
}
