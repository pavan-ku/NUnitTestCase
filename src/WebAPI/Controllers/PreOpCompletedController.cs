using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.PreOpCompleted;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PreOpCompletedController : NaavaControllerBase
    {
        private readonly IPreOpCompletedService _preOpCompletedService;
        private readonly ILogger<PreOpCompletedController> _logger;
        public PreOpCompletedController(IPreOpCompletedService preOpCompletedService)
        {
            _preOpCompletedService = preOpCompletedService;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of PreopCompleted");
            var result = await _preOpCompletedService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromForm] PreOpCompletedRequest model)
        {
            Log.Information("Create PreOpCompleted {@model}", model);
            var result = await _preOpCompletedService.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromForm] PreOpCompletedRequest model)
        {
            Log.Information("Update PreOpCompleted {@model}", model);
            var result = await _preOpCompletedService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete PreopCompleted with id {@id}", id);
            var result = await _preOpCompletedService.DeleteAsync(id);
            return Ok(result);
        }
        [HttpGet("Download")]
        public async Task<IActionResult>DownloadFileAsync(int Id,string filename)
        {
            Log.Information("Downloading the  File{@Id},Id");
            var result = await _preOpCompletedService.DownloadFileAsync(Id, filename);
            byte[] content= Convert.FromBase64String(result.Content);
            return File(content, System.Net.Mime.MediaTypeNames.Application.Octet, result.Name);
        }
    }
}
