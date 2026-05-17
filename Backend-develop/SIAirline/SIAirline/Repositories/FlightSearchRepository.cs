using Microsoft.EntityFrameworkCore;
using SIAirline.Data;
using SIAirline.Models;

namespace SIAirline.Repositories
{
    public class FlightSearchRepository : IFlightSearchRepository
    {
        private readonly ApplicationDbContext _context;

        public FlightSearchRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Flight>> SearchFlightsAsync(string? from, string? to, DateTime? date, string? priceClass)
        {
            var query = _context.Flights
                .Include(f => f.DepartureDestination)
                .Include(f => f.ArrivalDestination)
                .Include(f => f.Fares)                
                .AsQueryable();

            query = query.Where(f => f.Status != FlightStatus.Cancelled);

            if (!string.IsNullOrEmpty(from))
            {
                query = query.Where(f =>
                    f.DepartureDestination.CityCode.ToLower() == from.ToLower() ||
                    f.DepartureDestination.AirportCode.ToLower() == from.ToLower() ||
                    f.DepartureDestination.Name.ToLower() == from.ToLower()
                );
            }

            if (!string.IsNullOrEmpty(to))
            {
                query = query.Where(f =>
                    f.ArrivalDestination.CityCode.ToLower() == to.ToLower() ||
                    f.ArrivalDestination.AirportCode.ToLower() == to.ToLower() ||
                    f.ArrivalDestination.Name.ToLower() == to.ToLower()
                );
            }

            if (date.HasValue)
            {
                query = query.Where(f => f.DepartureTime.Date == date.Value.Date);
            }

            if (!string.IsNullOrEmpty(priceClass))
            {
                string lowerPriceClass = priceClass.ToLower();

                query = query.Where(f => f.Fares != null);

                switch (lowerPriceClass)
                {
                    case "e":
                        query = query.Where(f => f.Fares.EconomyPrice != null);
                        break;

                    case "b":
                        query = query.Where(f => f.Fares.BusinessPrice != null);
                        break;

                    case "f":
                        query = query.Where(f => f.Fares.FirstClassPrice != null);
                        break;

                    default:
                        query = query.Where(f =>
                            (f.Fares.FirstClassPrice != null && (f.Fares.BusinessPrice != null || f.Fares.EconomyPrice != null) || (f.Fares.BusinessPrice != null && f.Fares.EconomyPrice != null)
                        ));
                        break;
                }
            
            }

            return await query.ToListAsync();
        }
    }
}
