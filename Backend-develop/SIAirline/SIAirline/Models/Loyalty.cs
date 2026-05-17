using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIAirline.Models
{
    public class Loyalty
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public double Points { get; set; } = 0; // Proslogodišnje bodovi
        [Required]
        public LoyaltyClass Class { get; set; } = LoyaltyClass.Bronze;

        [Required]
        public DateTime LastEvaluationDate { get; set; } = DateTime.UtcNow;

        // Tier qualification tracking
        public DateTime? TierQualifiedDate { get; set; }
        public DateTime? LastTierChangeDate { get; set; }
        [Required]
        public int BookingCount { get; set; } = 0; // Proslogodišnje rezervacije
        public Customer? Customer { get; set; }
        public ICollection<LoyaltyTransaction> LoyaltyTransactions { get; set; } = new List<LoyaltyTransaction>();
    }
}