
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SIAirline.Models
{
    public enum DestinationType
    {
        Active,
        Inactive
    }
    public class Destination
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Name { get; set; }

        [Required]
        [MaxLength(255)]
        public string CityCode { get; set; }

        [Required]
        [MaxLength(3)]
        public string AirportCode { get; set; }

        [Required]
        public DestinationType Status { get; set; } = DestinationType.Active;

        // Navigation properties for related Flights
        [JsonIgnore]
        public ICollection<Flight>? DepartureFlights { get; set; }
        [JsonIgnore]
        public ICollection<Flight>? ArrivalFlights { get; set; }
    }
}

