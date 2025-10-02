using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class Servicio
{
    public int Id { get; set; }

    public int IdEmpresa { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? Icono { get; set; }

    public virtual ICollection<Colaboradore> Colaboradores { get; set; } = new List<Colaboradore>();

    public virtual ICollection<ConsultasMotivo> ConsultasMotivos { get; set; } = new List<ConsultasMotivo>();

    public virtual Empresa IdEmpresaNavigation { get; set; } = null!;

    public virtual ICollection<Reclamo> Reclamos { get; set; } = new List<Reclamo>();

    public virtual ICollection<ResolucionesTipo> ResolucionesTipos { get; set; } = new List<ResolucionesTipo>();

    public virtual ICollection<ServiciosAsociado> ServiciosAsociados { get; set; } = new List<ServiciosAsociado>();
}
