using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class ReclamosMunicipalidad
{
    public int Id { get; set; }

    public string RazonSocial { get; set; } = null!;

    public string Dni { get; set; } = null!;

    public string Direccion { get; set; } = null!;

    public string? Telefono { get; set; }

    public string? Imagen { get; set; }

    public string? Ubicacion { get; set; }

    public int? IdCategoria { get; set; }

    public int? IdSubCategoria { get; set; }

    public int? IdSubCategoriaDetalle { get; set; }

    public string? Descripcion { get; set; }

    public string? Estado { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public DateTime? FechaResolucion { get; set; }

    public string? DescripcionResolucion { get; set; }

    public int? IdAccountChatwoot { get; set; }

    public int? ConversationIdChatwoot { get; set; }

    public string? WpId { get; set; }

    public virtual ReclamosCategoriasMunicipalidad? IdCategoriaNavigation { get; set; }

    public virtual ReclamosSubCategoriasDetalleMunicipalidad? IdSubCategoriaDetalleNavigation { get; set; }

    public virtual ReclamosSubCategoriasMunicipalidad? IdSubCategoriaNavigation { get; set; }
}
