using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.RoleSpecificDocument;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleSpecificDocController : NaavaControllerBase
    {
        private readonly IRoleSpecificDocumentService _Service;
        public RoleSpecificDocController(IRoleSpecificDocumentService service)
        {
            _Service = service;

        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of RoleSpecificDocuments");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] RoleSpecificDocumentRequest model)
        {
            Log.Information("Creating new RoleSpecificDocument{@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] RoleSpecificDocumentRequest model)
        {
            Log.Information("Updating RoleSpecificDocument{@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete RoleSpecificDocument with id {@id}", id);
            var result = await _Service.DeleteAsync(id);
            return Ok(result);
        }
    }
}
