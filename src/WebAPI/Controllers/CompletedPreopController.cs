//using Microsoft.AspNetCore.Mvc;
//using Naava.Application.DTO.CompletedPreOp;
//using Naava.Application.Interfaces;
//using Naava.Common;
//using Naava.WebAPI.Controllers.BaseController;

//namespace Naava.WebAPI.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class CompletedPreopController : NaavaControllerBase
//    {

//        private readonly ICompletedPreopService _completedPreopService;
//        private readonly ILogger<CompletedPreopController> _logger;
//        public CompletedPreopController(ICompletedPreopService CompletedPreOPService,
//                              ILogger<CompletedPreopController> logger)
//        {
//            _completedPreopService = CompletedPreOPService;
//           
//        }

//        [HttpPost("Get")]
//        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
//        {
//             Log.Information("List of CompletedPreop");
//            var result = await _completedPreopService.GetAsync(filterCondition);
//            return Ok(result.APIResponse);
//        }


//        [HttpPost("Create")]
//        public async Task<IActionResult> CreateAsync([FromBody] CompletedPreOpRequest model)
//        {
//             Log.Information("Create CompletedPreop {@model}", model);
//            var result = await _completedPreopService.CreateAsync(model);
//            return Ok(result.APIResponse);
//        }

//        [HttpPost("Update")]
//        public async Task<IActionResult> UpdateAsync([FromBody] CompletedPreOpRequest model)
//        {
//             Log.Information("Update CompletedPreop {@model}", model);
//            var result = await _completedPreopService.UpdateAsync(model);
//            return Ok(result.APIResponse);
//        }
//        [HttpPost("Delete")]
//        public async Task<IActionResult> DeleteAsync(int id)
//        {
//             Log.Information("Delete CompletedPreop with id {@id}", id);
//            var result = await _completedPreopService.DeleteAsync(id);
//            return Ok(result);
//        }

//    }
//}
