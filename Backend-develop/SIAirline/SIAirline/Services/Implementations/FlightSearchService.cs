using SIAirline.Models;
using SIAirline.Repositories;
using SIAirline.Services.Interfaces;

namespace SIAirline.Services.Implementations
{
    public class FlightSearchService : IFlightSearchService
    {
        private readonly IFlightSearchRepository _flightSearchRepository;

        public FlightSearchService(IFlightSearchRepository flightSearchRepository)
        {
            _flightSearchRepository = flightSearchRepository;
        }

        public async Task<IEnumerable<Flight>> SearchFlightsAsync(string? from, string? to, DateTime? date, string? seatClass)
        {
            var flights = await _flightSearchRepository.SearchFlightsAsync(from, to, date, seatClass);
            return flights;
        }
    }
}