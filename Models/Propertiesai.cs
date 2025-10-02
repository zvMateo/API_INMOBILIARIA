using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inmobiliaria_API.Models;

public partial class Propertiesai
{
    public int Id { get; set; }

    public string? Name { get; set; }
    public string? Detail { get; set; }

    public int? Typepropertyid { get; set; }
    public int? Operationpropertyid { get; set; }
    public int? Zoneid { get; set; }
    public int? Currencyid { get; set; }

    public string? Address { get; set; }
    public string? Lat { get; set; }
    public string? Lng { get; set; }

    public decimal? Price { get; set; }
    public int? Room { get; set; }
    public decimal? Size { get; set; }
    public bool? Furnished { get; set; }
    public bool? Pet { get; set; }
    public bool? Parking { get; set; }
    public bool? Terrace { get; set; }

    [Column("whatsapp")]
    public string? Whatsapp { get; set; }

    [Column("email")]
    public string? Email { get; set; }

    // 👇 siempre existe en la tabla como boolean

    [Column("active")]
    public bool Active { get; set; } = true;

    // 🔗 Relaciones
    public virtual Typespropertiesai? TypepropertyNavigation { get; set; }
    public virtual Operationspropertiesai? OperationpropertyNavigation { get; set; }
    public virtual Zonesai? ZoneNavigation { get; set; }
    public virtual Currenciesai? CurrencyNavigation { get; set; }

    public virtual ICollection<Propertiesimagesai> Propertiesimagesais { get; set; } = new List<Propertiesimagesai>();
}
