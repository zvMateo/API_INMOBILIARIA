using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inmobiliaria_API.Models;

public partial class Localitiesai
{
    public long Id { get; set; }
    public string? Name { get; set; }
    public bool? Active { get; set; }

    [Column("provinceid")]
    public long? Provinceid { get; set; }

    // 🔗 Relaciones
    public virtual Provincesai? Province { get; set; }
    public virtual ICollection<Zonesai> Zonesais { get; set; } = new List<Zonesai>();
}

