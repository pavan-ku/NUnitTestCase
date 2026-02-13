using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.Tenant;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TenantController : NaavaControllerBase
    {
        private readonly ITenantService _tenantService;

        public TenantController(ITenantService tenantService)
        {
            _tenantService = tenantService;
        }

        [HttpPost("Get")]
        //[ValidateAntiForgeryToken]
        //[HasPermission(NaavaPermissions.TenantList)]
        public async Task<IActionResult> GetTenants([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of Tenant");
            var tenantList = await _tenantService.GetAsync(filterCondition);

            return Ok(tenantList.APIResponse);
        }

        [HttpPost("Create")]
        //[ValidateAntiForgeryToken]
        //[HasPermission(NaavaPermissions.TenantCreate)]
        public async Task<IActionResult> CreateTenant(TenantRequest input)
        {
            Log.Information("Creating new Tenant {@model}", input);
            var status = await _tenantService.CreateAsync(input);

            return Ok(status.APIResponse);
        }


        [HttpPost("Update")]
        //[ValidateAntiForgeryToken]
        //[HasPermission(Example6Permissions.TenantUpdate)]
        public async Task<IActionResult> Update(TenantRequest input)
        {
            Log.Information("Updating Tenant {@model}", input);
            var status = await _tenantService.UpdateAsync(input);

            return Ok(status);
        }


        [HttpPost("Delete")]
        //[ValidateAntiForgeryToken]
        //[HasPermission(Example6Permissions.TenantDelete)]
        public async Task<IActionResult> Delete(int input)
        {
            Log.Information("Deleting the Tenant with id {@id}", input);
            var status = await _tenantService.DeleteAsync(input);

            return Ok(status);
        }


    }
}
