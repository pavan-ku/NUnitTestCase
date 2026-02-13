using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.InsuranceBasicDetail;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InsuranceBasicDetailController : NaavaControllerBase
    {
        private readonly IInsuranceBasicDetailService _Service;
        private IWebHostEnvironment _webHostingEnvironment;

        public InsuranceBasicDetailController(IInsuranceBasicDetailService service, IWebHostEnvironment webHostingEnvironment)
        {
            _Service = service;
            _webHostingEnvironment = webHostingEnvironment;
        }

        [HttpPost("getAllInsurance")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of InsuranceBasicDetail");
            var insurance = await _Service.GetAsync(filterCondition);
            return Ok(insurance.APIResponse);
        }

        [HttpPost("createInsurance")]
        public async Task<IActionResult> CreateAsync([FromForm] InsuranceBasicDetailRequest model)
        {
            Log.Information("Create InsuranceBasicDetail {@model}", model);
            var insurance = await _Service.CreateAsync(model);
            return Ok(insurance.APIResponse);
        }

        [HttpPost("Upsert")]
        public async Task<IActionResult> UpsertAsync([FromForm] InsuranceBasicDetailRequest model)
        {
            Log.Information("Creating or updating InsuranceBasicDetail");
            var result = await _Service.UpsertAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPut("updateInsurance")]
        public async Task<IActionResult> UpdateIncomCategoryAsync([FromForm] InsuranceBasicDetailRequest model)
        {
            Log.Information("Update InsuranceBasicDetail {@model}", model);
            var insurance = await _Service.UpdateAsync(model);
            return Ok(insurance.APIResponse);
        }

        [HttpPut("deleteInsurance")]
        public async Task<IActionResult> DeleteUserAsync(int id)
        {
            Log.Information("Delete InsuranceBasicDetail with id {@id}", id);
            var insurance = await _Service.DeleteAsync(id);
            return Ok(insurance);
        }
        [HttpGet("GetContent")]
        public async Task<IActionResult> GetContentAsync(int Id)
        {

            var result = await _Service.GetFileContentAsync(Id);
            return Ok(result);
        }
    }
}
