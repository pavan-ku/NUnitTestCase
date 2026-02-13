using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.AppointmentSlots;
using Naava.Application.DTO.AzureFunction;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentSlotsController : NaavaControllerBase
    {
        private readonly IAppointmentSlotsService _appointmentSlotsService;
        public AppointmentSlotsController(IAppointmentSlotsService appointmentSlotsService)
        {
            _appointmentSlotsService = appointmentSlotsService;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of AppointmentSlots");
            var result = await _appointmentSlotsService.GetAsync(filterCondition);
            return Ok(result?.APIResponse);
        }

        [AllowAnonymous]
        [HttpPost("GetForVA")]
        public async Task<IActionResult> GetForVAAsync([FromBody] TenantIdRequest model)
        {
            Log.Information("List of AppointmentSlots");
            var result = await _appointmentSlotsService.GetForVAAsync(model);
            return Ok(result?.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] AppointmentSlotsRequest model)
        {
            Log.Information("Create AppointmentSlots{@model}", model);
            var result = await _appointmentSlotsService.CreateAsync(model);
            return Ok(result?.APIResponse);
        }

        [HttpPost("CreateCustomSlots")]
        public async Task<IActionResult> CreateCustomSlotsAsync([FromBody] CustomAppointmentSlotsRequest model)
        {
            Log.Information("Create AppointmentSlots{@model}", model);
            var result = await _appointmentSlotsService.CreateCustomSlotsAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("AppointmentTimeTrigger")]
        public async Task<IActionResult> AppointmentSlotTimeTriggerAsync([FromBody] TenantIdRequest model)
        {
            var result = await _appointmentSlotsService.AppointmentSlotTimeTriggerAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] AppointmentSlotsRequest model)
        {
            var result = await _appointmentSlotsService.UpdateAsync(model);
            return Ok(result?.APIResponse);
        }

        [AllowAnonymous]
        [HttpPost("UpdateForVA")]
        public async Task<IActionResult> UpdateForVAAsync([FromBody] AppointmentSlotsUpdateForVARequest model)
        {
            var result = await _appointmentSlotsService.UpdateForVAAsync(model);
            return Ok(result?.APIResponse);
        }
    }
}