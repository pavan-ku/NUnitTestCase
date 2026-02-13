using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.NotesCategory;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace naava.webAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotesCategoryController : NaavaControllerBase
    {
        private readonly INotesCategoryService _notesCategoryService;
        private IWebHostEnvironment _webHostingEnvironment;

        public NotesCategoryController(INotesCategoryService notesCategoryService, IWebHostEnvironment webHostingEnvironment)
        {
            _notesCategoryService = notesCategoryService;
            _webHostingEnvironment = webHostingEnvironment;
        }
        [HttpPost("getNoteCategory")]
        public async Task<IActionResult> GetByCategoryAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of NotesCategory");
            var notesCategory = await _notesCategoryService.GetAsync(filterCondition);
            return Ok(notesCategory.APIResponse);
        }

        [HttpPost("createNoteCategory")]
        public async Task<IActionResult> CreateNotesCategoryAsync(NotesCategoryRequest models)
        {
            Log.Information("Create NotesCategory {@model}", models);
            var notesCategory = await _notesCategoryService.CreateAsync(models);
            return Ok(notesCategory.APIResponse);
        }

        //[HttpPut("updateNote")]
        //public async Task<IActionResult> UpdateNotesCategoryAsync(NotesRequest model)
        //{
        //    var notesCategory = await _notesService.UpdateAsync(model);
        //    return Ok(notesCategory.APIResponse);
        //}
        //[HttpDelete("deleteHoliday")]
        //public async Task<IActionResult> DeleteUserAsync(int id)
        //{
        //    var notnotesCategory = await _notesService.DeleteAsync(id);
        //    return Ok(notesCategory);
        //}
    }
}
