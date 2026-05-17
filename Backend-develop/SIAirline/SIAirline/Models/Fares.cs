using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace SIAirline.Models
{
    [Index(nameof(FareCode), IsUnique = true)]
    public class Fares
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(50)]
        [Required]
        public required string FareCode { get; set; }
 

        [Required]
        public float EconomyPrice { get; set; }

        [Required]
        public float BusinessPrice { get; set; }

        [Required]
        public float FirstClassPrice { get; set; }

        [Required]
        public float BronzeTierDiscount { get; set; }

        [Required]
        public float SilverTierDiscount { get; set; }

        [Required]
        public float GoldTierDiscount { get; set; }

        [Required]
        public float PlatinumTierDiscount { get; set; }

        [Required]
        public float DiamondTierDiscount { get; set; }

        [Required]
        public DateTime ValidFrom { get; set; } // Start date of validity period

        [Required]
        public DateTime ValidTo { get; set; } // End date of validity period

        // Navigation property for Flights (one-to-many relationship)
        [JsonIgnore]
        public ICollection<Flight>? Flights { get; set; }
    }
}