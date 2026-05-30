using Microsoft.AspNetCore.Mvc;
using NoteManager.Models;
using NoteManager.Services;

namespace NoteManager.Controllers
{
    [ApiController]
    [Route("api/notes")]
    public class NotesController : ControllerBase
    {
        private readonly INoteService _service;
        public NotesController(INoteService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Note>>> GetAll()
        {
            var notes = await _service.GetAllAsync();
            return Ok(notes);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Note>> GetById(Guid id)
        {
            var note = await _service.GetByIdAsync(id);
            if (note is null)
                return NotFound();
            return Ok(note);
        }

        [HttpPost]
        public async Task<ActionResult<Note>> Create([FromBody] Note request)
        {
            try
            {
                var created = await _service.CreateAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] Note note)
        {
            var updated = await _service.UpdateAsync(id, note);
            if (!updated)
                return NotFound();
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}