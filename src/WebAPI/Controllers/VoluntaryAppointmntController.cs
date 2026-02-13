using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.VoluntaryAppointment;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VoluntaryAppointmntController : NaavaControllerBase
    {
        private readonly IVoluntaryAppointment _voluntaryAppointment;
        public VoluntaryAppointmntController(IVoluntaryAppointment voluntaryAppointment)
        {
            _voluntaryAppointment = voluntaryAppointment;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of VoluntaryAppointment");
            var result = await _voluntaryAppointment.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] VoluntaryAppointmentRequest model)
        {
            Log.Information("Create VoluntaryAppointment {@model}", model);
            var result = await _voluntaryAppointment.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] VoluntaryAppointmentRequest model)
        {
            Log.Information("Update VoluntaryAppointment {@model}", model);
            var result = await _voluntaryAppointment.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete VoluntaryAppointment with id {@id}", id);
            var result = await _voluntaryAppointment.DeleteAsync(id);
            return Ok(result);
        }


    }
}
