using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.AssignTask;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssignTaskController : NaavaControllerBase
    {
        private readonly IAssignTaskService _Service;
        public AssignTaskController(IAssignTaskService Service)
        {
            _Service = Service;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of AssignNaavaTask");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromForm] AssignNaavaTaskRequest model)
        {
            Log.Information("Create AssignNaavaTask {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromForm] AssignNaavaTaskRequest model)
        {
            Log.Information("Update AssignNaavaTask {@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete AssignNaavaTask {@id}", id);
            var result = await _Service.DeleteAsync(id);
            return Ok(result);
        }
        [HttpGet("Dowlloadfile")]
        public async Task<IActionResult> DownloadFileAsync(int Id)
        {
            Log.Information("Downloading the Assigned Task File{@Id},Id");
            var result = await _Service.DownloadAsync(Id);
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
