//using Microsoft.AspNetCore.Mvc;
//using Naava.Application.DTO.PreOpActivityInsurerCarePlan;
//using Naava.Application.Interfaces;
//using Naava.Common;
//using Naava.WebAPI.Controllers.BaseController;

//namespace Naava.WebAPI.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class PreOpInsurercarePlanController : NaavaControllerBase
//    {

//        private readonly IPreOpActivityInsurerCarePlan _preOpActivityInsurerCarePlan;
//        private readonly ILogger<PreOpInsurercarePlanController> _logger;
//        public PreOpInsurercarePlanController(IPreOpActivityInsurerCarePlan preOpActivityInsurerCarePlan,
//                              ILogger<PreOpInsurercarePlanController> logger)
//        {
//            _preOpActivityInsurerCarePlan = preOpActivityInsurerCarePlan;
//           
//        }

//        [HttpPost("Get")]
//        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
//        {
//             Log.Information("List of PreOpActivityInsurerCarePlan");
//            var result = await _preOpActivityInsurerCarePlan.GetAsync(filterCondition);
//            return Ok(result.APIResponse);
//        }


//        [HttpPost("Create")]
//        public async Task<IActionResult> CreateAsync([FromBody] PreOpActivityInsurerCarePlanRequest model)
//        {
//             Log.Information("Create PreOpActivityInsurerCarePlan {@model}", model);
//            var result = await _preOpActivityInsurerCarePlan.CreateAsync(model);
//            return Ok(result.APIResponse);
//        }

//        [HttpPost("Update")]
//        public async Task<IActionResult> UpdateAsync([FromBody] PreOpActivityInsurerCarePlanRequest model)
//        {
//             Log.Information("Update PreOpActivityInsurerCarePlan {@model}", model);
//            var result = await _preOpActivityInsurerCarePlan.UpdateAsync(model);
//            return Ok(result.APIResponse);
//        }
//        [HttpPost("Delete")]
//        public async Task<IActionResult> DeleteAsync(int id)
//        {
//             Log.Information("Delete PreOpActivityInsurerCarePlan with id {@id}", id);
//            var result = await _preOpActivityInsurerCarePlan.DeleteAsync(id);
//            return Ok(result);
//        }
//    }
//}
