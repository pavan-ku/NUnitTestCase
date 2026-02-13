using Microsoft.AspNetCore.Mvc;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NaavaTaskVideoController : NaavaControllerBase
    {
        private readonly INaavaTaskVideoService _taskVideoService;
        private IWebHostEnvironment _webHostingEnviron;
        public NaavaTaskVideoController(INaavaTaskVideoService taskVideoService,
            IWebHostEnvironment webHostingEnviron)
        {
            _taskVideoService = taskVideoService;
            _webHostingEnviron = webHostingEnviron;
        }
        [HttpPost("GetNaavaTaskVideo")]
        public async Task<IActionResult> GetByCategoryAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Video");
            var video = await _taskVideoService.GetAsync(filterCondition);
            return Ok(video.APIResponse);
        }
    }
}
