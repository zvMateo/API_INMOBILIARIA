using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class Currenciesai
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public bool? Active { get; set; }

    public string? Symbol { get; set; }

    public virtual ICollection<Propertiesai> Propertiesais { get; set; } = new List<Propertiesai>();
}
