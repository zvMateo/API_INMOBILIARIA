using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inmobiliaria_API.Models;

public partial class Propertiesimagesai
{
    public int Id { get; set; }

    public int? Propertyid { get; set; }

    public string? Url { get; set; }

    [Column("active")]
    public bool? Active { get; set; }

    public virtual Propertiesai? Property { get; set; }
}
