using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NVProjectLab.Application.DTOs.Notes;
using NVProjectLab.Application.Interfaces.Services;

namespace NVProjectLab.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class NotesController : ControllerBase
{
    private readonly INoteService _noteService;

    public NotesController(INoteService noteService)
    {
        _noteService = noteService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<NoteDto>>> GetAll()
    {
        var notes = await _noteService.GetAllAsync();

        return Ok(notes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<NoteDto>> GetById(int id)
    {
        var note = await _noteService.GetByIdAsync(id);

        if (note is null)
            return NotFound("Note not found.");

        return Ok(note);
    }

    [HttpPost]
    public async Task<ActionResult<NoteDto>> Create(
        [FromBody] CreateNoteDto dto)
    {
        var note = await _noteService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = note.Id },
            note
        );
    }
}
