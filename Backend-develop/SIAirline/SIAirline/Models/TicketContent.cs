using System.ComponentModel.DataAnnotations;

namespace SIAirline.Models
{
    public enum TicketStatus
    {
        Open,
        InProgress,
        Resolved,
        Closed,
        Reopened
    }

    public class TicketContent
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Text { get; set; }

        [Required]
        public DateTime PostedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public TicketStatus Status { get; set; }

        // Foreign key
        [Required]
        public int TicketId { get; set; }

        // Navigation property
        public Ticket Ticket { get; set; }

        // boolean to indicate if the ticket is an admin reply
        public bool IsAdminReply { get; set; } = false;
    }
}
