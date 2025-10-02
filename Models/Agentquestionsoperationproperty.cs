using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class Agentquestionsoperationproperty
{
    public int Id { get; set; }

    public int Typeid { get; set; }

    public string Questions { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
