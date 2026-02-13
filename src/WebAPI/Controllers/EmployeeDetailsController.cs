using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.AssignRoles;
using Naava.Application.DTO.EmployeeDetail;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeDetailsController : NaavaControllerBase
    {
        private readonly IEmployeeDetailService _employeeDetailsService;
        public EmployeeDetailsController(IEmployeeDetailService employeeDetailService)
        {
            _employeeDetailsService = employeeDetailService;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> Get([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of EmployeeDetail");
            var result = await _employeeDetailsService.GetAsync(filterCondition);
            return Ok(result?.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] EmployeeDetailRequest model)
        {
            Log.Information("Create EmployeeDetail {@model}", model);
            var result = await _employeeDetailsService.CreateAsync(model);
            return Ok(result?.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] EmployeeDetailUpdateRequest model)
        {
            Log.Information("Update EmployeeDetail {@model}", model);
            var result = await _employeeDetailsService.UpdateAsync(model);
            return Ok(result?.APIResponse);
        }

        [HttpPost("AssignRoles")]
        public async Task<IActionResult> AssignRolesAsync(AssignRoleRequest request)
        {
            Log.Information("Assign EmployeeDetail {@request}", request);
            var result = await _employeeDetailsService.AssignRoles(request);
            return Ok(result.APIResponse);
        }
        [HttpPost("Complete-Onboarding")]
        public async Task<IActionResult> CompleteOnboardingAsync(EmployeeOnboardingRequest request)
        {
            Log.Information("Complete Onboarding {@request}", request);
            var result = await _employeeDetailsService.CompleteOnboarding(request);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete EmployeeDetail with id {@id}", id);
            var result = await _employeeDetailsService.DeleteAsync(id);
            return Ok(result);
        }
    }
}
