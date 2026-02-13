using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.CommunicationDetail;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommunicationDetailController : NaavaControllerBase
    {
        private readonly ICommunicationDetailsService _communicationDetailService;
        public CommunicationDetailController(ICommunicationDetailsService communicationDetailsService)
        {
            _communicationDetailService = communicationDetailsService;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> Get([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("Get Communication details");
            var result = await _communicationDetailService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] CommunicationDetailRequest model)
        {
            Log.Information("Create Communication details {model}", model);
            var result = await _communicationDetailService.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] CommunicationDetailRequest model)
        {
            Log.Information("Update Communication details {model}", model);
            var result = await _communicationDetailService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        //[HttpPost("Delete")]
        //public async Task<IActionResult> DeleteAsync(Guid id)
        //{
        //    var result = await _communicationDetailService.DeleteAsync(id);
        //    return Ok(result);
        //}


    }
}
