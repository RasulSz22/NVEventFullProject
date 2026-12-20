using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NVProjectLab.Domain.Common;

namespace NVProjectLab.Domain.Entities;

public class Note : BaseEntity
{
    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;
}
