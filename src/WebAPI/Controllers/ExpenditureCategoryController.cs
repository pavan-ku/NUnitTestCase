using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.ExpenditureCategory;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenditureCategoryController : NaavaControllerBase
    {
        private readonly IExpenditureCategoryService _expenditureCategoryService;
        public ExpenditureCategoryController(IExpenditureCategoryService expenditureCategoryService)
        {
            _expenditureCategoryService = expenditureCategoryService;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of ExpenditureCategory");
            var result = await _expenditureCategoryService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] ExpenditureCategoryRequest model)
        {
            Log.Information("Create ExpenditureCategory {@model}", model);
            var result = await _expenditureCategoryService.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] ExpenditureCategoryRequest model)
        {
            Log.Information("Update ExpenditureCategory {@model}", model);
            var result = await _expenditureCategoryService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete ExpenditureCategory with id {@id}", id);
            var result = await _expenditureCategoryService.DeleteAsync(id);
            return Ok(result);
        }
    }
}
