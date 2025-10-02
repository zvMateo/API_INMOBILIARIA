using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inmobiliaria_API.Models;

public partial class Zonesai
{
    public int Id { get; set; }  
    public string? Name { get; set; }
    public bool? Active { get; set; }
    public long? Localityid { get; set; }   
    public Localitiesai? Locality { get; set; }

    [Column("provinceid")]
    public int? Provinceid { get; set; }
    public virtual ICollection<Propertiesai> Propertiesais { get; set; } = new List<Propertiesai>();
}
