using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class ReclamosCategoriasMunicipalidad
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<ReclamosMunicipalidad> ReclamosMunicipalidads { get; set; } = new List<ReclamosMunicipalidad>();

    public virtual ICollection<ReclamosSubCategoriasDetalleMunicipalidad> ReclamosSubCategoriasDetalleMunicipalidads { get; set; } = new List<ReclamosSubCategoriasDetalleMunicipalidad>();

    public virtual ICollection<ReclamosSubCategoriasMunicipalidad> ReclamosSubCategoriasMunicipalidads { get; set; } = new List<ReclamosSubCategoriasMunicipalidad>();
}
