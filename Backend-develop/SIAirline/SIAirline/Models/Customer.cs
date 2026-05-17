using System.ComponentModel.DataAnnotations;

namespace SIAirline.Models
{
    public enum Gender
    {
        Male,
        Female,
    }

    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }

        [Required]
        public DateOnly DateOfBirth { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; }

        [Required]
        [MaxLength(255)]
        public string Email { get; set; }

        public DateTime? LastLogin { get; set; }

        [Required]
        public bool IsVerified { get; set; }

        [Required]
        [MaxLength(100)]
        public string VerificationToken { get; set; }

        [Required]
        [MaxLength(100)]
        public string ResetToken { get; set; }

        public DateTime? ResetTokenExpires { get; set; }

        public double LoyaltyPoints { get; set; }

        [Required]
        public int LoyaltyId { get; set; }

        public ICollection<Feedback> FeedbackEntries { get; set; } = new List<Feedback>();


        //Navigation properties for related Bookings
        public ICollection<Booking>? Bookings { get; set; }

        //Navigation properties for related Tickets
        public ICollection<Ticket>? Tickets { get; set; }
        public ICollection<LoyaltyTransaction> LoyaltyTransactions { get; set; } = new List<LoyaltyTransaction>();
        public Loyalty? Loyalty { get; set; }
    }
}