using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.ServicePanel;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace naava.webAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicePanelController : NaavaControllerBase
    {
        private readonly IServicePanelService _servicePanelService;
        private IWebHostEnvironment _webHostingEnvironment;

        public ServicePanelController(IServicePanelService servicePanelService, IWebHostEnvironment webHostingEnvironment)
        {
            _servicePanelService = servicePanelService;
            _webHostingEnvironment = webHostingEnvironment;
        }

        [HttpPost("getAllServicePanel")]
        public async Task<IActionResult> GetByCategoryAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of GetByCategory {@GetByCategory}", filterCondition);
            var servicePanel = await _servicePanelService.GetAsync(filterCondition);
            return Ok(servicePanel.APIResponse);
        }



        [HttpPost("createServicePanel")]
        public async Task<IActionResult> CreateServicePanelAsync(ServicePanelRequest model)
        {
            Log.Information("Creating new ServicePanel {@model}", model);
            var servicePanel = await _servicePanelService.CreateAsync(model);
            return Ok(servicePanel.APIResponse);
        }

        [HttpPut("updateServicePanel")]
        public async Task<IActionResult> UpdateServicePanelAsync(ServicePanelRequest model)
        {
            Log.Information("Updating ServicePanel{@model}", model);
            var servicePanel = await _servicePanelService.UpdateAsync(model);
            return Ok(servicePanel.APIResponse);
        }
        //[HttpDelete("deleteServicePanel")]
        //public async Task<IActionResult> DeleteServicePanelAsync(int id)
        //{
        //    var survey = await _servicePanelService.DeleteAsync(id);
        //    return Ok(survey);
        //}
    }
}
