using SIAirline.Models;

public interface IFlightNotificationService
{
    Task NotifyFlightCancellationAsync(int flightId);
    Task NotifyFlightStatusChangeAsync(int flightId, FlightStatus oldStatus, FlightStatus newStatus);
}