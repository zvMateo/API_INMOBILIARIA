using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class Image
{
    public Guid Id { get; set; }

    public DateTime? Createdate { get; set; }

    public string Url { get; set; } = null!;

    public string Sessionid { get; set; } = null!;
}
