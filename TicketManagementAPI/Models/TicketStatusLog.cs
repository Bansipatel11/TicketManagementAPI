using System;
using System.Collections.Generic;

namespace TicketManagementAPI.Models;

public partial class TicketStatusLog
{
    public int Id { get; set; }

    public int TicketId { get; set; }

    public string OldStatus { get; set; } = null!;

    public string NewStatus { get; set; } = null!;

    public int? ChangedBy { get; set; }

    public byte[] ChangedAt { get; set; } = null!;

    public virtual User? ChangedByNavigation { get; set; }

    public virtual Ticket Ticket { get; set; } = null!;
}
