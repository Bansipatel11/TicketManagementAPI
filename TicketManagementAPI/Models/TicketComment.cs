using System;
using System.Collections.Generic;

namespace TicketManagementAPI.Models;

public partial class TicketComment
{
    public int Id { get; set; }

    public int TicketId { get; set; }

    public int UserId { get; set; }

    public string Comment { get; set; } = null!;

    public byte[] CreatedAt { get; set; } = null!;

    public virtual Ticket Ticket { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}

public class commentTicketDto
{
    public string Comment { get; set; } = null!;
}
