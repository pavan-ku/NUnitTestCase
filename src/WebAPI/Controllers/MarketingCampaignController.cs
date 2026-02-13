using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.MarketingCampaign;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarketingCampaignController : NaavaControllerBase
    {
        private readonly IMarketingCampaign _marketingCampaign;
        public MarketingCampaignController(IMarketingCampaign marketingCampaign)
        {
            _marketingCampaign = marketingCampaign;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of MarketingCampaign");
            var result = await _marketingCampaign.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] MarketingCampaignRequest model)
        {
            Log.Information("Create MarketingCampaign {@model}", model);
            var result = await _marketingCampaign.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] MarketingCampaignRequest model)
        {
            Log.Information("Update MarketingCampaign {@model}", model);
            var result = await _marketingCampaign.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete MarketingCampaign with id {@id}", id);
            var result = await _marketingCampaign.DeleteAsync(id);
            return Ok(result);
        }


    }
}
