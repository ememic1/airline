using System.ComponentModel.DataAnnotations;


namespace SIAirline.Models
{
    public enum BookingStatus
    {
        Pending = 0,
        Confirmed = 1,
        Canceled = 2
    }

    public class Booking 
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int FlightId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        public SeatClass SeatClass { get; set; }

        public string SeatNumber { get; set; }

        public DateTime BookingTime { get; set; }

        public BookingStatus Status { get; set; } 

        public string ExtraReservations { get; set; }

        //Navigation properties
        public Flight? Flight { get; set; }
        public Customer? Customer { get; set; }

    }
}

