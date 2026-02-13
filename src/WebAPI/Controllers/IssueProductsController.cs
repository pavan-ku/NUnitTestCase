using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.IssueProducts;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IssueProductsController : NaavaControllerBase
    {
        private readonly IIssueProductService _Service;
        public IssueProductsController(IIssueProductService service)
        {
            _Service = service;

        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of IssueProducts");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] IssueProductsRequest model)
        {
            Log.Information("Creating new IssueProducts{@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }
    }
}
