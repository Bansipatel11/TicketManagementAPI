using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketManagementAPI.Models;

public partial class Ticket
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    [Required]
    [MinLength(5, ErrorMessage ="Title Must be atleast 5 char")]
    public string Title { get; set; } = null!;
    [Required]
    [MinLength(10, ErrorMessage = "Title Must be atleast 5 char")]
    public string Description { get; set; } = null!;

    public string Status { get; set; } = null!;
    [Required]
    public string Priority { get; set; } = null!;

    public int CreatedBy { get; set; }

    public int? AssignedTo { get; set; }

    public byte[] CreatedAt { get; set; } = null!;

    public virtual User? AssignedToNavigation { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<TicketComment> TicketComments { get; set; } = new List<TicketComment>();

    public virtual ICollection<TicketStatusLog> TicketStatusLogs { get; set; } = new List<TicketStatusLog>();
}

public class TicketDto
{
    [Required]
    [MinLength(5, ErrorMessage = "Title Must be atleast 5 char")]
    public string Title { get; set; } = null!;
    [Required]
    [MinLength(10, ErrorMessage = "Title Must be atleast 5 char")]
    public string Description { get; set; } = null!;
    public string Priority { get; set; } = null!;
}

public class AssignTicketDto
{
    public int AssignedTo { get; set; }
}

public class StatusTicketDto
{
    public string Status { get; set; } = null!;
}