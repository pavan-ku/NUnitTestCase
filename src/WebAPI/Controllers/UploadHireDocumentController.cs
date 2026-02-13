using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.UploadHireDocument;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadHireDocumentController : NaavaControllerBase
    {
        private readonly IUploadHireDocumentService _Service;
        public UploadHireDocumentController(IUploadHireDocumentService Service)
        {
            _Service = Service;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of UploadHireDocument");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateAsync([FromForm] UploadHireDocumentRequest model)
        {
            Log.Information("Create UploadHireDocument {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromForm] UploadHireDocumentRequest model)
        {
            Log.Information("Update UploadHireDocument {@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete UploadHireDocument {@id}", id);
            var result = await _Service.DeleteAsync(id);
            return Ok(result);
        }
        [HttpGet("Download")]
        public async Task<IActionResult> DownloadFileAsync(int Id, string filename)
        {

            var result = await _Service.DownloadFileAsync(Id, filename);
            byte[] filecontent = Convert.FromBase64String(result.Content);
            return File(filecontent, System.Net.Mime.MediaTypeNames.Application.Octet, result.Name);
        }
        [HttpGet("GetContent")]
        public async Task<IActionResult> GetContentAsync(int Id, string filename)
        {

            var result = await _Service.DownloadFileAsync(Id, filename);
            return Ok(result);
        }
    }
}
