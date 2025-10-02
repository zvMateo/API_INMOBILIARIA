using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class Empresa
{
    public int Id { get; set; }

    public string RazonSocial { get; set; } = null!;

    public string? NombreFantasia { get; set; }

    public string Cuit { get; set; } = null!;

    public string? Estado { get; set; }

    public virtual ICollection<Canale> Canales { get; set; } = new List<Canale>();

    public virtual ICollection<Colaboradore> Colaboradores { get; set; } = new List<Colaboradore>();

    public virtual ICollection<ConsultasMotivo> ConsultasMotivos { get; set; } = new List<ConsultasMotivo>();

    public virtual ICollection<Estado> Estados { get; set; } = new List<Estado>();

    public virtual ICollection<Reclamo> Reclamos { get; set; } = new List<Reclamo>();

    public virtual ICollection<ResolucionesTipo> ResolucionesTipos { get; set; } = new List<ResolucionesTipo>();

    public virtual ICollection<Servicio> Servicios { get; set; } = new List<Servicio>();

    public virtual ICollection<ServiciosAsociado> ServiciosAsociados { get; set; } = new List<ServiciosAsociado>();
}
