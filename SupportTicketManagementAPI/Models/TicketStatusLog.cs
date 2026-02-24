using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SupportTicketManagementAPI.Models;

public partial class TicketStatusLog
{
    [Key]
    public int Id { get; set; }

    public int? TicketId { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string OldStatus { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string NewStauts { get; set; } = null!;

    public int? ChangedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ChangedAt { get; set; }

    [ForeignKey("ChangedBy")]
    [InverseProperty("TicketStatusLogs")]
    public virtual User? ChangedByNavigation { get; set; }

    [ForeignKey("TicketId")]
    [InverseProperty("TicketStatusLogs")]
    public virtual Ticket? Ticket { get; set; }
}
