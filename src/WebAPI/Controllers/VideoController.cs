using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.Video;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoController : NaavaControllerBase
    {
        private readonly IVideoService _Service;
        private IWebHostEnvironment _webHostingEnvironment;

        public VideoController(IVideoService Service, IWebHostEnvironment webHostingEnvironment)
        {
            _Service = Service;
            _webHostingEnvironment = webHostingEnvironment;
        }

        [HttpPost("getAllVideos")]
        public async Task<IActionResult> GetByCategoryAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Video");
            var video = await _Service.GetAsync(filterCondition);
            return Ok(video.APIResponse);
        }

        [DisableRequestSizeLimit]
        [HttpPost("createVideo")]
        public async Task<IActionResult> CreateVideoAsync([FromForm] VideoRequest model)
        {
            Log.Information("Create Video {@model}", model);
            var video = await _Service.CreateAsync(model);
            return Ok(video.APIResponse);
        }

        [DisableRequestSizeLimit]
        [HttpPut("updateVideo")]
        public async Task<IActionResult> UpdateVideoAsync([FromForm] VideoRequest model)
        {

            var video = await _Service.UpdateAsync(model);
            return Ok(video.APIResponse);
        }

        [HttpPut("deleteVideo")]
        public async Task<IActionResult> DeleteVideoAsync(int id)
        {
            Log.Information("Delete Video with id {@id}", id);
            var video = await _Service.DeleteAsync(id);
            return Ok(video);
        }

        [HttpGet("Download")]
        public async Task<IActionResult> DownloadFileAsync(int Id, string filename)
        {
            Log.Information("Downloading the Video File{@Id},Id");
            var result = await _Service.DownloadFileAsync(Id, filename);
            byte[] filecontent = Convert.FromBase64String(result.Content);
            return File(filecontent, System.Net.Mime.MediaTypeNames.Application.Octet, result.Name);
        }

        [HttpGet("GetContent")]
        public async Task<IActionResult> GetContentAsync(int Id, string filename)
        {
            Log.Information("Get the File Content of {@Id}", Id);
            var result = await _Service.DownloadFileAsync(Id, filename);
            return Ok(result);
        }
    }
}
