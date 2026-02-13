using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.ForecastCharges;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ForecastChargesController : NaavaControllerBase
    {
        private readonly IForecastChargesService _Service;
        public ForecastChargesController(IForecastChargesService Service)
        {
            _Service = Service;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of forecast Charges");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("MultipleCreate")]
        public async Task<IActionResult> CreateAsync([FromBody] ForecastChargesRequest[] model)
        {
            Log.Information("Create new Forecast Charges{@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("UpSert")]
        public async Task<IActionResult> UpsertAsync([FromBody] ForecastChargesRequest[] models)
        {
            Log.Information("Creating or Forecast Charges");
            var result = await _Service.UpsertAsync(models);
            return Ok(result.APIResponse);
        }
    }
}
