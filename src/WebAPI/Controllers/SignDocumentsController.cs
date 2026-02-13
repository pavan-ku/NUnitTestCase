using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.SignDocuments;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SignDocumentsController : NaavaControllerBase
    {
        private readonly ISignDocuments _signDocuments;
        public SignDocumentsController(ISignDocuments signDocuments)
        {
            _signDocuments = signDocuments;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of SignDocuments {@Get}", filterCondition);
            var result = await _signDocuments.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] SignDocumentsRequest model)
        {
            Log.Information("Creating new SignDocuments {@model}", model);
            var result = await _signDocuments.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] SignDocumentsRequest model)
        {
            Log.Information("Updating SignDocuments {@model}", model);
            var result = await _signDocuments.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Deleting the SignDocuments with id {@id}", id);
            var result = await _signDocuments.DeleteAsync(id);
            return Ok(result);
        }
        [HttpGet("GetIPAddress")]
        public ActionResult<string> GetIPAddress()
        {
            // Fetch the IP address from the current HTTP context
            string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            return ipAddress;
        }
    }
}
