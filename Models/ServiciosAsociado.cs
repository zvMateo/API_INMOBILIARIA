using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class ServiciosAsociado
{
    public int Id { get; set; }

    public int IdEmpresa { get; set; }

    public int IdServicio { get; set; }

    public int IdAsociado { get; set; }

    public virtual Asociado IdAsociadoNavigation { get; set; } = null!;

    public virtual Empresa IdEmpresaNavigation { get; set; } = null!;

    public virtual Servicio IdServicioNavigation { get; set; } = null!;
}
