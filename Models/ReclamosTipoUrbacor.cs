using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class ReclamosTipoUrbacor
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<ReclamosUrbacor> ReclamosUrbacors { get; set; } = new List<ReclamosUrbacor>();
}
