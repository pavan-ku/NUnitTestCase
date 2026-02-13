using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.UploadOfferLetter;
using Naava.Application.Interfaces;
using Naava.Common;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadOfferLetterController : ControllerBase
    {
        private readonly IUploadOfferLetterService _Service;
        public UploadOfferLetterController(IUploadOfferLetterService service)
        {
            _Service = service;

        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Offer Letters");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromForm] UploadOfferLetterRequest model)
        {
            Log.Information("Creating new Offer Letter{@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromForm] UploadOfferLetterRequest model)
        {
            Log.Information("Update Offer Letter{@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpGet("Download")]
        public async Task<IActionResult> DownloadFileAsync(int Id, string filename)
        {
            Log.Information("Downloading the  File{@Id},Id");
            var result = await _Service.DownloadFileAsync(Id, filename);
            byte[] filecontent = Convert.FromBase64String(result.Content);
            return File(filecontent, System.Net.Mime.MediaTypeNames.Application.Octet, result.Name);
        }

    }
}
