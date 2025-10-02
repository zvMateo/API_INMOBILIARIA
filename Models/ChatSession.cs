using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class ChatSession
{
    public long Id { get; set; }

    public string SessionId { get; set; } = null!;

    public string Platform { get; set; } = null!;

    public string? CurrentStep { get; set; }

    public string? UsuarioDni { get; set; }

    public int? AsociadoId { get; set; }

    public string? UsuarioNombre { get; set; }

    public string? UsuarioDomicilio { get; set; }

    public string? UsuarioTelefono { get; set; }

    public string? UsuarioEmail { get; set; }

    public string? ServiciosDisponibles { get; set; }

    public string? ServicioSeleccionado { get; set; }

    public int? ServicioId { get; set; }

    public int? EmpresaId { get; set; }

    public string? MotivosDisponibles { get; set; }

    public string? MotivoSeleccionado { get; set; }

    public int? MotivoId { get; set; }

    public string? DomicilioProblema { get; set; }

    public string? DescripcionProblema { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? ExpiresAt { get; set; }
}
