using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SIAirline.Data;
using SIAirline.Models;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

public class FlightStatusUpdateService : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<FlightStatusUpdateService> _logger;
    private readonly FlightStatusUpdateIntervalService _intervalService;

    public FlightStatusUpdateService(IServiceProvider services, ILogger<FlightStatusUpdateService> logger, FlightStatusUpdateIntervalService intervalService)
    {
        _services = services;
        _logger = logger;
        _intervalService = intervalService;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Flight status update service started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var now = DateTime.UtcNow.AddHours(2);

                var flights = await db.Flights
                    .Where(f => f.Status != FlightStatus.Cancelled &&
                                f.Status != FlightStatus.Flown &&
                                f.DepartureTime <= now.AddMinutes(10) && // Only consider flights within reasonable window
                                f.ArrivalTime >= now.AddMinutes(-30))  // and up to 30 mins after arrival
                    .ToListAsync(stoppingToken);

                _logger.LogInformation($"Number of flights to process: {flights.Count}");

                foreach (var flight in flights)
                {
                    var departure = flight.DepartureTime;
                    var arrival = flight.ArrivalTime;
                    var timeSinceDeparture = now - departure;
                    var timeSinceArrival = now - arrival;

                    // Update based on time
                    if (flight.Status == FlightStatus.Scheduled && timeSinceDeparture.TotalMinutes >= 0 && timeSinceDeparture.TotalMinutes < 5)
                    {
                        flight.Status = FlightStatus.Departed;
                    }
                    else if ((flight.Status == FlightStatus.Departed || flight.Status == FlightStatus.Scheduled) && timeSinceDeparture.TotalMinutes >= 5)
                    {
                        flight.Status = FlightStatus.InAir;
                    }
                    else if (flight.Status == FlightStatus.InAir && timeSinceArrival.TotalMinutes >= 0 && timeSinceArrival.TotalMinutes < 5)
                    {
                        flight.Status = FlightStatus.Landed;
                    }
                    else if ((flight.Status == FlightStatus.Landed || flight.Status == FlightStatus.InAir) && timeSinceArrival.TotalMinutes >= 5)
                    {
                        flight.Status = FlightStatus.Flown;
                    }
                    
                }

                await db.SaveChangesAsync(stoppingToken);
                _logger.LogInformation("Flight statuses updated successfully.");
                _logger.LogInformation("Time difference: {TimeDifference}", DateTime.Now - DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating flight statuses.");
            }

            await Task.Delay(_intervalService.Interval, stoppingToken);
        }

        _logger.LogInformation("Flight status update service stopped.");
    }
}
