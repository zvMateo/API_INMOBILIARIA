using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class Reclamo
{
    public int Id { get; set; }

    public int IdEmpresa { get; set; }

    public int IdAsociado { get; set; }

    public int IdServicio { get; set; }

    public int? IdConsultaMotivo { get; set; }

    public int? IdColaborador { get; set; }

    public DateTime? FechaHoraCreacion { get; set; }

    public string? Domicilio { get; set; }

    public int? IdEstado { get; set; }

    public int? IdCanal { get; set; }

    public DateTime? FechaResolucion { get; set; }

    public string? Descripcion { get; set; }

    /// <summary>
    /// URL de imagen asociada al reclamo (opcional)
    /// </summary>
    public string? ImagenUrl { get; set; }

    public virtual Asociado IdAsociadoNavigation { get; set; } = null!;

    public virtual Canale? IdCanalNavigation { get; set; }

    public virtual Colaboradore? IdColaboradorNavigation { get; set; }

    public virtual ConsultasMotivo? IdConsultaMotivoNavigation { get; set; }

    public virtual Empresa IdEmpresaNavigation { get; set; } = null!;

    public virtual Estado? IdEstadoNavigation { get; set; }

    public virtual Servicio IdServicioNavigation { get; set; } = null!;
}
