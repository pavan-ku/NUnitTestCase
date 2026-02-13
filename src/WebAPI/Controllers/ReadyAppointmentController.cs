using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.ReadyAppointmentTemplate;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReadyAppointmentController : NaavaControllerBase
    {
        private readonly IReadyAppointmentTemplate _readyAppointmentTemplateService;
        public ReadyAppointmentController(IReadyAppointmentTemplate readyAppointment)
        {
            _readyAppointmentTemplateService = readyAppointment;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of ReadyAppointmentTemplate", filterCondition);
            var result = await _readyAppointmentTemplateService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] ReadyAppointmentTemplateRequest model)
        {
            Log.Information("Creating new QuestionnairePattern{@model}", model);
            var result = await _readyAppointmentTemplateService.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] ReadyAppointmentTemplateRequest model)
        {
            Log.Information("Updating ReadyAppointmentTemplate {@model}", model);
            var result = await _readyAppointmentTemplateService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete ReadyAppointmentTemplate with id {@id}", id);
            var result = await _readyAppointmentTemplateService.DeleteAsync(id);
            return Ok(result);
        }
        //[HttpPost("uploadTemplate")]
        //public async Task<IActionResult> UploadVideo(IFormFile files)
        //{
        //    var result = await _readyAppointmentTemplateService.UploadTemplate(files);
        //    return Ok(result);
        //}
    }
}
