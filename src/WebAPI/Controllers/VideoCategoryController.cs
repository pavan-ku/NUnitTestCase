using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.VideoCategory;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class VideoCategoryController : NaavaControllerBase
    {
        public readonly IVideoCategoryService _videoCategoryService;
        public VideoCategoryController(IVideoCategoryService videoCategoryService)
        {
            _videoCategoryService = videoCategoryService;

        }

        [HttpPost("Get")]
        public IActionResult GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of VideoCategory");
            var cat = _videoCategoryService.GetAsync(filterCondition);
            return Ok(cat.Result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] VideoCategoryRequest model)
        {
            Log.Information("Create VideoCategory {@model}", model);
            var result = await _videoCategoryService.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPut("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] VideoCategoryRequest model)
        {
            Log.Information("Update VideoCategory {@model}", model);
            var result = await _videoCategoryService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
    }
}
