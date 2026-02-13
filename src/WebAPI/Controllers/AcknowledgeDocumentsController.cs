using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.AcknowledgeDocuments;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AcknowledgeDocumentsController : NaavaControllerBase
    {
        private readonly IAcknowledgeDocumentsService _Service;
        public AcknowledgeDocumentsController(IAcknowledgeDocumentsService Service)
        {
            _Service = Service;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of AcknowledgeDocuments");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] UpdateAcknowledgeDocumentsRequest[] model)
        {

            Log.Information("Update AcknowledgeDocuments {@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] AcknowledgeDocumentsRequest[] model)
        {

            Log.Information("Create AcknowledgeDocuments {@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }
    }
}
