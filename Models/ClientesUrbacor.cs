using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class ClientesUrbacor
{
    public int Id { get; set; }

    public string NroCliente { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? Dni { get; set; }

    public virtual ICollection<ReclamosUrbacor> ReclamosUrbacors { get; set; } = new List<ReclamosUrbacor>();
}
