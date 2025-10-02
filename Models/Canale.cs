using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class Canale
{
    public int Id { get; set; }

    public int IdEmpresa { get; set; }

    public string Descripcion { get; set; } = null!;

    public bool? Activo { get; set; }

    public virtual Empresa IdEmpresaNavigation { get; set; } = null!;

    public virtual ICollection<Reclamo> Reclamos { get; set; } = new List<Reclamo>();
}
