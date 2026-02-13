using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.ReceivedStock;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReceivedStockController : NaavaControllerBase
    {
        private readonly IReceivedStock _RecivedStock;
        public ReceivedStockController(IReceivedStock receivedStock)
        {
            _RecivedStock = receivedStock;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Received Stock {@List}", filterCondition);
            var result = await _RecivedStock.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] ReceivedStockRequest model)
        {
            Log.Information("Creating new ReceivedStock {@model}", model);
            var result = await _RecivedStock.CreateAsync(model);
            return Ok(result.APIResponse);
        }

    }
}
