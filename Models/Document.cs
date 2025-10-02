using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class Document
{
    public long Id { get; set; }

    public string? Content { get; set; }

    public string? Metadata { get; set; }
}
