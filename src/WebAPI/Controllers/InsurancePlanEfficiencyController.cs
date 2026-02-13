using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.InsurancePlanEfficiency;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InsurancePlanEfficiencyController : NaavaControllerBase
    {
        private readonly IInsurancePlanEfficiencyService _Service;
        private IWebHostEnvironment _webHostingEnvironment;

        public InsurancePlanEfficiencyController(IInsurancePlanEfficiencyService service, IWebHostEnvironment webHostingEnvironment)
        {
            _Service = service;
            _webHostingEnvironment = webHostingEnvironment;

        }


        [HttpPost("getAllInsurancePlansEfficiency")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of InsurancePlanEfficiency");
            var insurancePlanEfficiency = await _Service.GetAsync(filterCondition);
            return Ok(insurancePlanEfficiency.APIResponse);
        }

        [HttpPost("createInsurancePlanEfficiency")]
        public async Task<IActionResult> CreateAsync(InsurancePlanEfficiencyRequest model)
        {
            Log.Information("Create InsurancePlanEfficiency {@model}", model);
            var insurancePlanEfficiency = await _Service.CreateAsync(model);
            return Ok(insurancePlanEfficiency.APIResponse);
        }

        [HttpPut("updateInsurancePlanEfficiency")]
        public async Task<IActionResult> UpdateAsync(InsurancePlanEfficiencyRequest model)
        {
            Log.Information("Update InsurancePlanEfficiency {@model}", model);
            var insurancePlanEfficiency = await _Service.UpdateAsync(model);
            return Ok(insurancePlanEfficiency.APIResponse);
        }

    }
}
