using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using NVProjectLab.Application.Interfaces.Repositories;
using NVProjectLab.Domain.Entities;

namespace NVProjectLab.Infrastructure.Repositories;

public class InMemoryNoteRepository : INoteRepository
{
    private readonly List<Note> _notes = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public Task<IEnumerable<Note>> GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult<IEnumerable<Note>>(
                _notes.ToList()
            );
        }
    }

    public Task<Note?> GetByIdAsync(int id)
    {
        lock (_lock)
        {
            var note = _notes.FirstOrDefault(x => x.Id == id);

            return Task.FromResult(note);
        }
    }

    public Task<Note> AddAsync(Note note)
    {
        lock (_lock)
        {
            note.Id = _nextId++;

            _notes.Add(note);

            return Task.FromResult(note);
        }
    }
}
