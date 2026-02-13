using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.NaavaTask;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NaavaTaskController : NaavaControllerBase
    {
        private readonly INaavaTaskService _Service;
        public NaavaTaskController(INaavaTaskService service)
        {
            _Service = service;

        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Task");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromForm] NaavaTaskRequest model)
        {
            Log.Information("Creating new Task{@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromForm] NaavaTaskRequest model)
        {
            Log.Information("Update Task{@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Deleting the Task with id {@id}", id);
            var result = await _Service.DeleteAsync(id);
            return Ok(result);
        }
        [HttpGet("Download")]
        public async Task<IActionResult> DownloadFileAsync(int Id, string filename)
        {
            Log.Information("Downloading the NaavaTask Resource File{@Id},Id");
            var result = await _Service.DownloadFileAsync(Id, filename);
            byte[] filecontent = Convert.FromBase64String(result.Content);
            return File(filecontent, System.Net.Mime.MediaTypeNames.Application.Octet, result.Name);
        }
        [HttpGet("GetContent")]
        public async Task<IActionResult> GetContentAsync(int Id, string filename)
        {
            Log.Information("Get the File Content of {@Id}", Id);
            var result = await _Service.GetFileContentAsync(Id, filename);
            return Ok(result);
        }
    }
}
