using System.ComponentModel.DataAnnotations;
namespace SIAirline.Models
{
    public class EmailSettings
    {
        public string SmtpServer { get; set; }
        public int SmtpPort { get; set; }
        public string SmtpUsername { get; set; }
        public string SmtpPassword { get; set; } 
        public string FromAddress { get; set; } 
        public string FromName { get; set; } 
        public string FrontendBaseUrl { get; set; } 
    }

    public class ForgotPasswordRequest
    {
        [Required(ErrorMessage = "E-mail adresa je obavezna.")]
        [EmailAddress(ErrorMessage = "Unesite valjanu e-mail adresu.")]
        public string Email { get; set; }
    }

     public class ResetPasswordRequest
        {
            [Required(ErrorMessage = "Token je obavezan.")]
            public string Token { get; set; }

            [Required(ErrorMessage = "Nova lozinka je obavezna.")]
            [MinLength(6, ErrorMessage = "Lozinka mora imati najmanje 6 znakova.")]
            public string NewPassword { get; set; }

            [Required(ErrorMessage = "Potvrda lozinke je obavezna.")]
            [Compare("NewPassword", ErrorMessage = "Lozinke se ne podudaraju.")]
            public string ConfirmPassword { get; set; }
        }

    public class ParsedPassengerInfo
    {
        public string CombinedName { get; set; }
        public string SeatDesignation { get; set; }
    }

        public class BookingDetails
    {
        public List<ParsedPassengerInfo> Passengers { get; set; } = new List<ParsedPassengerInfo>();
        public string BookingReference { get; set; }
        public string FlightNumber { get; set; }
        public string TravelClass { get; set; }
        public string DepartureAirportCode { get; set; }
        public string DepartureAirportName { get; set; }
        public DateTime DepartureTime { get; set; }
        public string ArrivalAirportCode { get; set; }
        public string ArrivalAirportName { get; set; }
        public DateTime ArrivalTime { get; set; }
        public decimal TotalPrice { get; set; }
        public string Currency { get; set; } = "EUR";
        public string PrimaryPassengerName { get; set; }
    }
}
