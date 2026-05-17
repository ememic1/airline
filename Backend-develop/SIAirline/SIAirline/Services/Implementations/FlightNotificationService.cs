using Microsoft.EntityFrameworkCore;
using SIAirline.Data;
using SIAirline.Models;
using SIAirline.Services.Interfaces;

public class FlightNotificationService : IFlightNotificationService
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<FlightNotificationService> _logger;

    public FlightNotificationService(
        ApplicationDbContext context,
        IEmailService emailService,
        ILogger<FlightNotificationService> logger)
    {
        _context = context;
        _emailService = emailService;
        _logger = logger;
    }

        public async Task NotifyFlightCancellationAsync(int flightId)
    {
        // Get the flight with all related bookings and customers
        var flight = await _context.Flights
            .Include(f => f.Bookings)
                .ThenInclude(b => b.Customer)
            .Include(f => f.DepartureDestination)
            .Include(f => f.ArrivalDestination)
            .FirstOrDefaultAsync(f => f.Id == flightId);

        if (flight == null)
        {
            _logger.LogWarning("Attempted to send cancellation notifications for non-existent flight ID: {FlightId}", flightId);
            return;
        }

        if (flight.Bookings == null || !flight.Bookings.Any())
        {
            _logger.LogInformation("No bookings found for cancelled flight ID: {FlightId}", flightId);
            return;
        }

        // Update all confirmed bookings to cancelled
        var confirmedBookings = flight.Bookings.Where(b => b.Status == BookingStatus.Confirmed).ToList();
        foreach (var booking in confirmedBookings)
        {
            _logger.LogInformation("Updating booking {BookingId} from Confirmed to Cancelled due to flight cancellation", booking.Id);
            booking.Status = BookingStatus.Canceled;
        }

        // Save booking status changes
        await _context.SaveChangesAsync();

        // Get unique customers (in case someone has multiple bookings)
        var customersToNotify = confirmedBookings
            .Select(b => b.Customer)
            .Where(c => c != null && !string.IsNullOrEmpty(c.Email))
            .DistinctBy(c => c.Id)
            .ToList();

        _logger.LogInformation("Sending cancellation notifications to {CustomerCount} customers for flight {FlightNumber}", 
            customersToNotify.Count, flight.FlightNumber);

        foreach (var customer in customersToNotify)
        {
            try
            {
                await SendCancellationEmailAsync(customer, flight);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send cancellation notification to customer {CustomerId} for flight {FlightId}", 
                    customer.Id, flightId);
            }
        }
    }

    public async Task NotifyFlightStatusChangeAsync(int flightId, FlightStatus oldStatus, FlightStatus newStatus)
    {
        // Only handle cancellations for now
        if (newStatus == FlightStatus.Cancelled)
        {
            await NotifyFlightCancellationAsync(flightId);
        }
    }

    private async Task SendCancellationEmailAsync(Customer customer, Flight flight)
    {
        var booking = flight.Bookings.FirstOrDefault(
            b => b.CustomerId == customer.Id
            && b.FlightId == flight.Id
        );

        // Format the email with similar styling to your booking confirmation
        var bookingDetails = new BookingDetails
        {
            FlightNumber = flight.FlightNumber,
            DepartureAirportCode = flight.DepartureDestination?.AirportCode,
            DepartureAirportName = flight.DepartureDestination?.Name,
            DepartureTime = flight.DepartureTime,
            TravelClass = booking.SeatClass.ToString(),
            ArrivalAirportCode = flight.ArrivalDestination?.AirportCode,
            ArrivalAirportName = flight.ArrivalDestination?.Name,
            ArrivalTime = flight.ArrivalTime,
            PrimaryPassengerName = $"{customer.FirstName} {customer.LastName}",
        };

        await _emailService.SendFlightCancellationEmailAsync(customer.Email, bookingDetails);
    }
}