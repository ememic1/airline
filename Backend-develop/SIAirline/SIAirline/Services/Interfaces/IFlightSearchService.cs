using SIAirline.Models;

namespace SIAirline.Services.Interfaces
{
    public interface IFlightSearchService
    {
        Task<IEnumerable<Flight>> SearchFlightsAsync(
            string? from, 
            string? to, 
            DateTime? date,
            string?  seatClass
            );
    }
}