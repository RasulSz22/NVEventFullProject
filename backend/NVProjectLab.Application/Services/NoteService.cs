using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using NVProjectLab.Application.DTOs.Notes;
using NVProjectLab.Application.Interfaces.Repositories;
using NVProjectLab.Application.Interfaces.Services;
using NVProjectLab.Domain.Entities;

namespace NVProjectLab.Application.Services;

public class NoteService : INoteService
{
    private readonly INoteRepository _noteRepository;

    public NoteService(INoteRepository noteRepository)
    {
        _noteRepository = noteRepository;
    }

    public async Task<IEnumerable<NoteDto>> GetAllAsync()
    {
        var notes = await _noteRepository.GetAllAsync();

        return notes.Select(MapToDto).ToList();
    }

    public async Task<NoteDto?> GetByIdAsync(int id)
    {
        var note = await _noteRepository.GetByIdAsync(id);

        if (note is null)
            return null;

        return MapToDto(note);
    }

    public async Task<NoteDto> CreateAsync(CreateNoteDto dto)
    {
        var note = new Note
        {
            Title = dto.Title.Trim(),
            Content = dto.Content.Trim()
        };

        var createdNote = await _noteRepository.AddAsync(note);

        return MapToDto(createdNote);
    }

    private static NoteDto MapToDto(Note note)
    {
        return new NoteDto
        {
            Id = note.Id,
            Title = note.Title,
            Content = note.Content,
            CreatedAt = note.CreatedAt
        };
    }
}
