using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIAirline.Models
{
    public class LoyaltyTransaction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public double Points { get; set; }

        [Required]
        public DateTime TransactionDate { get; set; }

        public int? BookingId { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        // Navigation properties
        public Customer Customer { get; set; }
        public Booking? Booking { get; set; }
    }
}