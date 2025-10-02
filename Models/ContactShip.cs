using System;
using System.Collections.Generic;

namespace Inmobiliaria_API.Models;

public partial class ContactShip
{
    public int Id { get; set; }

    public string? CallId { get; set; }

    public string? AgentId { get; set; }

    public string? ContactData { get; set; }

    public DateTime? CurrentDayTime { get; set; }

    public string? CallStatus { get; set; }

    public string? CallType { get; set; }

    public string? FromNumber { get; set; }

    public string? ToNumber { get; set; }

    public string? ToolName { get; set; }

    public string? Args { get; set; }

    public DateTime? CreatedAt { get; set; }
}
