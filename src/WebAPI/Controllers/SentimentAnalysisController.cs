using Microsoft.AspNetCore.Mvc;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SentimentAnalysisController : NaavaControllerBase
    {
        private readonly ISentimentAnalysisService _Service;
        public SentimentAnalysisController(ISentimentAnalysisService service)
        {
            _Service = service;

        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Sentiment Analysis");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

    }
}
