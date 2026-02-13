using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.OwnerNotes;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using Serilog;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OwnerNotesController : NaavaControllerBase
    {
        private readonly IOwnerNotesService _notesService;
        private IWebHostEnvironment _webHostingEnvironment;

        public OwnerNotesController(IOwnerNotesService notesService, IWebHostEnvironment webHostingEnvironment)
        {
            _notesService = notesService;

            _webHostingEnvironment = webHostingEnvironment;
        }
        [HttpPost("getNotes")]
        public async Task<IActionResult> GetByCategoryAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of OwnerNotes");
            var notes = await _notesService.GetAsync(filterCondition);
            return Ok(notes.APIResponse);
        }

        [HttpPost("createNote")]
        public async Task<IActionResult> CreateholidayAsync(OwnerNotesRequest models)
        {
            Log.Information("Create NotesCategory {@model}", models);
            var notes = await _notesService.CreateAsync(models);
            return Ok(notes.APIResponse);
        }

        [HttpPut("updateNote")]
        public async Task<IActionResult> UpdateholidaysAsync(OwnerNotesRequest model)
        {
            Log.Information("Update OwnerNotes {@model}", model);
            var notes = await _notesService.UpdateAsync(model);
            return Ok(notes.APIResponse);
        }
        [HttpDelete("deleteNotes")]
        public async Task<IActionResult> DeleteUserAsync(int id)
        {
            Log.Information("Delete OwnerNotes {@id}", id);
            var note = await _notesService.DeleteAsync(id);
            return Ok(note);
        }
    }
}
