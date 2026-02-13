using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.SuperBill;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuperBillController : NaavaControllerBase
    {
        private readonly ISuperBillService _Service;
        public SuperBillController(ISuperBillService service)
        {
            _Service = service;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of SuperBill");
            var result = await _Service.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] SuperBillRequest model)
        {
            Log.Information("Creating new SuperBill{@model}", model);
            var result = await _Service.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] SuperBillRequest model)
        {
            Log.Information("Update SuperBill{@model}", model);
            var result = await _Service.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Deleting the SuperBill{@id}", id);
            var result = await _Service.DeleteAsync(id);
            return Ok(result);
        }
    }
}
