using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SIAirline.Models
{
    public class Airline
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(2)]
        public string IATA { get; set; }

        [Required]
        [MaxLength(3)]
        public string ICAO { get; set; }

        [Required]
        [MaxLength(255)]
        public string Name { get; set; }

        // Navigation property for Aircraft (one-to-many relationship)
        [JsonIgnore]
        public ICollection<Aircraft>? Aircraft { get; set; }
    }
}