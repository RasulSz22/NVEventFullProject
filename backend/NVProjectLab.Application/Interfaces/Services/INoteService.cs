using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using NVProjectLab.Application.DTOs.Notes;

namespace NVProjectLab.Application.Interfaces.Services;

public interface INoteService
{
    Task<IEnumerable<NoteDto>> GetAllAsync();

    Task<NoteDto?> GetByIdAsync(int id);

    Task<NoteDto> CreateAsync(CreateNoteDto dto);
}
