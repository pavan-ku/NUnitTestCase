using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.PreAuthorization;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PreAuthorizationController : NaavaControllerBase
    {
        private readonly IPre_AuthorizationService _Service;
        public PreAuthorizationController(IPre_AuthorizationService service)
        {
            _Service = service;

        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Pre_Authorization Details");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromForm] PreAuthorizationRequest model)
        {
            Log.Information("Creating Pre_Authorization {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromForm] PreAuthorizationRequest model)
        {
            Log.Information("Updating Pre_Authorization {@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpGet("Dowlloadfile")]
        public async Task<IActionResult> DownloadFileAsync(int Id)
        {
            Log.Information("Downloading the PreAuthorization File{@Id},Id");
            var result = await _Service.DownloadFileAsync(Id);
            byte[] filecontent = Convert.FromBase64String(result.Content);
            return File(filecontent, System.Net.Mime.MediaTypeNames.Application.Octet, result.Name);
        }
        [HttpGet("GetContent")]
        public async Task<IActionResult> GetContentAsync(int Id, string filename)
        {
            Log.Information("Get the File Content of {@Id}", Id);
            var result = await _Service.DownloadFileAsync(Id);
            return Ok(result);
        }
    }
}
