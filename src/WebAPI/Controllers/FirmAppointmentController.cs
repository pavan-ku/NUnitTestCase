using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.FirmAppointment;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FirmAppointmentController : NaavaControllerBase
    {
        private readonly IFirmAppointmentService _Service;
        public FirmAppointmentController(IFirmAppointmentService Service)
        {
            _Service = Service;

        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Appointment List");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }
        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] FirmAppointmentRequest model)
        {
            Log.Information("Create new Appointment{@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] FirmAppointmentRequest model)
        {
            Log.Information("Update Appointment{@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
    }
}
