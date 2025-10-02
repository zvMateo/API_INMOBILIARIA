using Inmobiliaria_API.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

public class LocalidadesDTO
{
    public long Id { get; set; }   // 👈 ya está en long
    public string? Name { get; set; }
    public bool? Active { get; set; }

    [Column("provinceid")]
    public long? Provinceid { get; set; }   // 👈 FK como long
    public string? ProvinceName { get; set; }  // 👌 solo el nombre de la provincia

    public virtual ICollection<Zonesai> Zonesais { get; set; } = new List<Zonesai>();
}

public class LocalidadesCreateDTO
{
    public string? Name { get; set; }
    public bool? Active { get; set; }

    [Column("provinceid")]
    public long Provinceid { get; set; }   // 👈 obligatorio al crear
}

public class LocalidadesUpdateDTO
{
    public string? Name { get; set; }
    public bool? Active { get; set; }

    [Column("provinceid")]
    public long? Provinceid { get; set; }   // 👈 opcional al actualizar
}

public class LocalidadesDeleteDTO
{
    public long Id { get; set; }   // 👈 corregido a long
}
