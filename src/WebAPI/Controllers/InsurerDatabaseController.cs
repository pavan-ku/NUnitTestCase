using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.InsurerDatabase;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InsurerDatabaseController : NaavaControllerBase
    {
        private readonly IInsurerDatabaseService _Service;
        public InsurerDatabaseController(IInsurerDatabaseService Service)
        {
            _Service = Service;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of InsurerDatabase");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromForm] InsurerDatabaseRequest model)
        {
            Log.Information("Create InsurerDatabase {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromForm] InsurerDatabaseRequest model)
        {
            Log.Information("Update InsurerDatabase {@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var result = await _Service.DeleteAsync(id);
            return Ok(result);
        }
        [HttpGet("Dowlloadfile")]
        public async Task<IActionResult> DownloadFileAsync(int Id)
        {
            Log.Information("Downloading the Insurer DataBase File{@Id},Id");
            var result = await _Service.DownloadFileAsync(Id);
            byte[] filecontent = Convert.FromBase64String(result.Content);
            return File(filecontent, System.Net.Mime.MediaTypeNames.Application.Octet, result.Name);
        }
        [HttpGet("GetContent")]
        public async Task<IActionResult> GetContentAsync(int Id)
        {
            Log.Information("Get the File Content of {@Id}", Id);
            var result = await _Service.DownloadFileAsync(Id);
            return Ok(result);
        }
    }
}
