using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.InsurancePlan;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InsurancePlanController : NaavaControllerBase
    {

        private readonly IInsurancePlanService _Service;
        private IWebHostEnvironment _webHostingEnvironment;

        public InsurancePlanController(IInsurancePlanService service, IWebHostEnvironment webHostingEnvironment)
        {
            _Service = service;
            _webHostingEnvironment = webHostingEnvironment;

        }

        [HttpPost("getAllInsurancePlans")]
        public async Task<IActionResult> GetByCategoryAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of InsurancePlan");
            var insurancePlan = await _Service.GetAsync(filterCondition);
            return Ok(insurancePlan.APIResponse);
        }

        [HttpPost("createInsurancePlan")]
        public async Task<IActionResult> CreateIncomeCategoryAsync([FromForm] InsurancePlanRequest model)
        {
            Log.Information("Create InsurancePlan {@model}", model);
            var insurancePlan = await _Service.CreateAsync(model);
            return Ok(insurancePlan.APIResponse);
        }

        [HttpPut("updateInsurancePlan")]
        public async Task<IActionResult> UpdateIncomCategoryAsync([FromForm] InsurancePlanRequest model)
        {
            Log.Information("Update InsurancePlan {@model}", model);
            var insurancePlan = await _Service.UpdateAsync(model);
            return Ok(insurancePlan.APIResponse);
        }

    }
}

