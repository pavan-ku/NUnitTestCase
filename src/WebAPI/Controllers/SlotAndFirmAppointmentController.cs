using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.SlotAndFirmAppointment;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SlotAndFirmAppointmentController : NaavaControllerBase
    {
        private readonly ISlotAndFirmAppointmentService _Service;
        private readonly ILogger<SlotAndFirmAppointmentController> _logger;
        public SlotAndFirmAppointmentController(ISlotAndFirmAppointmentService Service,
                              ILogger<SlotAndFirmAppointmentController> logger)
        {
            _Service = Service;
            _logger = logger;
        }
        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            _logger.LogInformation("List of Appointment List");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }
        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] SlotAndFirmAppointmentRequest model)
        {
            _logger.LogInformation("Create new Appointment{@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] SlotAndFirmAppointmentRequest model)
        {
            _logger.LogInformation("Update Appointment{@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
    }
}
