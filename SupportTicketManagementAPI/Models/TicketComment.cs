using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SupportTicketManagementAPI.Models;

public partial class TicketComment
{
    [Key]
    public int Id { get; set; }

    public int? TicketId { get; set; }

    public int? UserId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string Comment { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [ForeignKey("TicketId")]
    [InverseProperty("TicketComments")]
    public virtual Ticket? Ticket { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("TicketComments")]
    public virtual User? User { get; set; }
}
