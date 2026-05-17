using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIAirline.Models
{
    public class Chat
    {
        [Key]
        public int Id { get; set; }

        // Link to the Ticket this chat is related to (1:1 relationship)
        [Required]
        public int TicketId { get; set; }

        // Navigation property to the related Ticket
        public Ticket Ticket { get; set; }

        public int? AdminId { get; set; }

        [ForeignKey("AdminId")]
        public User Admin { get; set; }

        // Collection of messages in this chat
        public ICollection<ChatContent> Contents { get; set; } = new List<ChatContent>();

        // Date and time the chat was initiated
        public DateTime DateStarted { get; set; } = DateTime.UtcNow;

        // Optional: Date and time the chat was ended
        public DateTime? DateEnded { get; set; }
    }
}
