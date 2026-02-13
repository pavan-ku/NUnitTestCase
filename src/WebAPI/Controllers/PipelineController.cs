using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.Pipeline;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PipelineController : NaavaControllerBase
    {
        private readonly IPipelineService _pipelineService;
        private IWebHostEnvironment _webHostingEnvironment;

        public PipelineController(IPipelineService pipeline, IWebHostEnvironment webHostingEnvironment)
        {
            _pipelineService = pipeline;
            _webHostingEnvironment = webHostingEnvironment;

        }

        [HttpPost("getAllPipeline")]
        public async Task<IActionResult> Get([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Pipeline");
            var pipeline = await _pipelineService.GetAsync(filterCondition);
            return Ok(pipeline.APIResponse);
        }

        [HttpPost("createPipeline")]
        public async Task<IActionResult> CreatePipelineAsync(PipelineRequest model)
        {
            Log.Information("Create Pipeline {@model}", model);
            var pipeline = await _pipelineService.CreateAsync(model);
            return Ok(pipeline.APIResponse);
        }

        [HttpPut("updatePipeline")]
        public async Task<IActionResult> UpdatePipelineAsync(PipelineRequest model)
        {
            Log.Information("Update Pipeline {@model}", model);
            var pipeline = await _pipelineService.UpdateAsync(model);
            return Ok(pipeline.APIResponse);
        }

    }
}




