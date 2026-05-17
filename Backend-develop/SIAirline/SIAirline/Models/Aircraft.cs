using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SIAirline.Models
{
    public class Aircraft
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Model { get; set; }

        [Required]
        [MaxLength(255)]
        public string Description { get; set; }

        [Required]
        [MaxLength(255)]
        public string RegistrationNumber { get; set; }

        // Foreign key for Airline
        [Required]
        public int AirlineId { get; set; }

        // Navigation property for Airline
        [ForeignKey("AirlineId")]
        public Airline? Airline { get; set; }

        // Navigation property for Flights (one-to-many relationship)
        // Ignore the Flights collection to break the cycle
        [JsonIgnore]
        public ICollection<Flight>? Flights { get; set; }
    }
}

