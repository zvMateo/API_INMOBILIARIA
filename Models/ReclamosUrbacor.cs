using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class ReclamosUrbacor
{
    public int Id { get; set; }

    public string Direccion { get; set; } = null!;

    public string? Barrio { get; set; }

    public string Descripcion { get; set; } = null!;

    public decimal? Latitud { get; set; }

    public decimal? Longitud { get; set; }

    public string? Foto { get; set; }

    public int? IdEstado { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public DateTime? FechaFin { get; set; }

    public int IdTipoReclamo { get; set; }

    public int? IdCliente { get; set; }

    /// <summary>
    /// URL de audio asociado al reclamo (opcional)
    /// </summary>
    public string? UrlAudio { get; set; }

    /// <summary>
    /// Descripción de la imagen asociada al reclamo (opcional)
    /// </summary>
    public string? DescripcionImagen { get; set; }

    public virtual ClientesUrbacor? IdClienteNavigation { get; set; }

    public virtual ReclamosTipoUrbacor IdTipoReclamoNavigation { get; set; } = null!;
}
