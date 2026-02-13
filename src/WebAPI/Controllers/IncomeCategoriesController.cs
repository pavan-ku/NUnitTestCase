using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.IncomeCategories;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncomeCategoriesController : NaavaControllerBase
    {
        private readonly IIncomeCategoriesService _incomeCategoriesService;
        public IncomeCategoriesController(IIncomeCategoriesService incomeCategoriesService)
        {
            _incomeCategoriesService = incomeCategoriesService;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of IncomeCategories");
            var result = await _incomeCategoriesService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] IncomeCategoriesRequest model)
        {
            Log.Information("Create IncomeCategories {@model}", model);
            var result = await _incomeCategoriesService.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] IncomeCategoriesRequest model)
        {
            Log.Information("Update IncomeCategories {@model}", model);
            var result = await _incomeCategoriesService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete IncomeCategories with id {@id}", id);
            var result = await _incomeCategoriesService.DeleteAsync(id);
            return Ok(result);
        }

    }
}
