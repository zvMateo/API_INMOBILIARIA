using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class Asociado
{
    public int Id { get; set; }

    public string Identificador { get; set; } = null!;

    public string RazonSocial { get; set; } = null!;

    public string? Domicilio { get; set; }

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public decimal? Saldo { get; set; }

    public DateOnly? FechaVencimientoSaldo { get; set; }

    public string? Estado { get; set; }

    public virtual ICollection<Reclamo> Reclamos { get; set; } = new List<Reclamo>();

    public virtual ICollection<ServiciosAsociado> ServiciosAsociados { get; set; } = new List<ServiciosAsociado>();
}
