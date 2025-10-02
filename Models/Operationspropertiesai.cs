using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class Operationspropertiesai
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public bool? Active { get; set; }

    public virtual ICollection<Propertiesai> Propertiesais { get; set; } = new List<Propertiesai>();
}
