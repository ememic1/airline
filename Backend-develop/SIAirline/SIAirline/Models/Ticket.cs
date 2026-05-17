using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SIAirline.Models
{
    public enum TicketCategory
    {
        General = 0,
        Billing = 1,
        Technical = 2,
        Baggage = 3,
        FlightIssue = 4,
        Refund = 5,
        Other = 6
    }

    public class Ticket
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(5)]
        public string TicketNumber { get; set; }

        [Required]
        public TicketCategory Category { get; set; }

        [Required]
        [StringLength(100)]
        public string Subject { get; set; }

        [Required]
        public int CustomerId { get; set; }

        public bool hasChat { get; set; } = false;
        // Navigation properties
        public Customer Customer { get; set; }
        public ICollection<TicketContent> Contents { get; set; } = new List<TicketContent>();

        public Chat Chat { get; set; }

        // Date created for sorting/filtering
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    }
}
