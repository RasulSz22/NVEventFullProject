using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using NVProjectLab.Domain.Entities;

namespace NVProjectLab.Application.Interfaces.Repositories;

public interface INoteRepository
{
    Task<IEnumerable<Note>> GetAllAsync();

    Task<Note?> GetByIdAsync(int id);

    Task<Note> AddAsync(Note note);
}
