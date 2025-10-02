using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class ReclamosSubCategoriasDetalleMunicipalidad
{
    public int Id { get; set; }

    public int IdCategoria { get; set; }

    public int IdSubCategoria { get; set; }

    public int? IdSubCategoriaDetalle { get; set; }

    public string Nombre { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ReclamosCategoriasMunicipalidad IdCategoriaNavigation { get; set; } = null!;

    public virtual ReclamosSubCategoriasMunicipalidad IdSubCategoriaNavigation { get; set; } = null!;

    public virtual ICollection<ReclamosMunicipalidad> ReclamosMunicipalidads { get; set; } = new List<ReclamosMunicipalidad>();
}
