using SIAirline.Models;

namespace SIAirline.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetLink);
        Task SendBookingConfirmationEmailAsync(string toEmail, BookingDetails bookingDetails, string manageBookingUrl);
        Task SendFlightCancellationEmailAsync(string toEmail, BookingDetails flightDetails);
    }
}
