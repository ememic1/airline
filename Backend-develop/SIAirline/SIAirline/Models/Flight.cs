using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIAirline.Models
{
    public class Flight
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AirlineId { get; set; }

        [Required]
        [MaxLength(20)]
        public string FlightNumber { get; set; }

        [Required]
        public int AircraftId { get; set; }

        [Required]
        public int DepartureDestinationId { get; set; }

        [Required]
        public int ArrivalDestinationId { get; set; }

        [Required]
        public DateTime DepartureTime { get; set; }

        [Required]
        public DateTime ArrivalTime { get; set; }

        [Required]
        public FlightStatus Status { get; set; }

        [Required]
        [MaxLength(7)]
        public string Schedule { get; set; } // Days of operation (e.g. "1234567" for every day)

        [Required]
        public DateTime ValidFrom { get; set; } // Start date of validity period

        [Required]
        public DateTime ValidTo { get; set; } // End date of validity period

        public int? FaresId { get; set; }

        [Required]
        public int Capacity { get; set; }

        [Required]
        public int AvailableSeats { get; set; }

        // Bool to indicate if the flight was delayed
        public bool IsDelayed { get; set; }

        // Navigation properties
        [ForeignKey("AircraftId")]
        public Aircraft? Aircraft { get; set; }

        [ForeignKey("DepartureDestinationId")]
        public Destination? DepartureDestination { get; set; }

        [ForeignKey("ArrivalDestinationId")]
        public Destination? ArrivalDestination { get; set; }

        [ForeignKey("FaresId")]
        public Fares? Fares { get; set; }

        public ICollection<Booking>? Bookings { get; set; }
    }
}