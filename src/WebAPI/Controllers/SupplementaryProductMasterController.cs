using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.SupplementaryProductMaster;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplementaryProductMasterController : NaavaControllerBase
    {
        private readonly ISupplementaryProductMasterService _Service;
        public SupplementaryProductMasterController(ISupplementaryProductMasterService Service)
        {
            _Service = Service;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Supplementary Product Master");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromForm] SupplementaryProductMasterRequest model)
        {
            Log.Information("Creating new Supplementary Product Master {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromForm] SupplementaryProductMasterRequest model)
        {
            Log.Information("Updating Supplementary Product Master {@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Deleting the Supplementary Product Master {@id}", id);
            var result = await _Service.DeleteAsync(id);
            return Ok(result);
        }
        [HttpGet("Dowlloadfile")]
        public async Task<IActionResult> DownloadFileAsync(int Id)
        {
            Log.Information("Downloading the SupplementaryProductMaster File{@Id},Id");
            var result = await _Service.DownloadFileAsync(Id);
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
