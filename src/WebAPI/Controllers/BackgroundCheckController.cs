using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.BackgroundCheck;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BackgroundCheckController : NaavaControllerBase
    {
        private readonly IBackgroundCheckService _Service;
        public BackgroundCheckController(IBackgroundCheckService service)
        {
            _Service = service;

        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of BackgroundChecks");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result?.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromForm] BackgroundCheckRequest model)
        {
            Log.Information("Creating new BackgroundCheck {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result?.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromForm] BackgroundCheckRequest model)
        {
            Log.Information("Update BackgroundCheck {@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result?.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Deleting the Background with id {@id}", id);
            var result = await _Service.DeleteAsync(id);
            return Ok(result);
        }

        [HttpGet("Dowlloadfile")]
        public async Task<IActionResult> DownloadFileAsync(int Id)
        {
            Log.Information("Downloading the BcakgroundCheck File {@Id} ,Id");
            var result = await _Service.DownloadFileAsync(Id);
            byte[] fileContent = Convert.FromBase64String(result.Content);
            return File(fileContent, System.Net.Mime.MediaTypeNames.Application.Octet, result.Name);
        }
        [HttpGet("GetFileContent")]
        public async Task<IActionResult> GetFileContentAsync(int Id, string fileName)
        {
            Log.Information("Get File Content of {@ID}", Id);
            var result = await _Service.DownloadFileAsync(Id);
            return Ok(result);
        }
    }
}
