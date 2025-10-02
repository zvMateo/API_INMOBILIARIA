using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class Provincesai
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public bool? Active { get; set; }

    public virtual ICollection<Localitiesai> Localitiesais { get; set; } = new List<Localitiesai>();
}
