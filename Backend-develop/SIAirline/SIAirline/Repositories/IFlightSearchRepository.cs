using SIAirline.Models;

namespace SIAirline.Repositories
{
    public interface IFlightSearchRepository
    {
        Task<IEnumerable<Flight>> SearchFlightsAsync(
            string? from, 
            string? to, 
            DateTime? date,
            string? seatClass
        );
    }
}