using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIAirline.Data;
using SIAirline.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace SIAirline.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyticsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AnalyticsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private async Task<object> GetFlightStatistics()
        {
            var delayedCount = await _context.Flights.CountAsync(f => f.IsDelayed && f.Status == FlightStatus.Flown);
            var cancelledCount = await _context.Flights.CountAsync(f => f.Status == FlightStatus.Cancelled);
            var normalCount = await _context.Flights.CountAsync(f => f.Status == FlightStatus.Flown && !f.IsDelayed);

            return new
            {
                Delayed = delayedCount,
                Cancelled = cancelledCount,
                Normal = normalCount
            };
        }

        private async Task<object> GetBusiestRoutes()
        {
            var routes = await _context.Flights
                .Where(f => f.DepartureDestination != null && f.ArrivalDestination != null)
                .Select(f => new
                {
                    DepartureCode = f.DepartureDestination.AirportCode,
                    ArrivalCode = f.ArrivalDestination.AirportCode
                })
                .GroupBy(f => new { f.DepartureCode, f.ArrivalCode })
                .Select(g => new
                {
                    Route = $"{g.Key.DepartureCode} - {g.Key.ArrivalCode}",
                    Count = g.Count()
                })
                .OrderByDescending(r => r.Count)
                .Take(5)
                .ToListAsync();

            return routes;
        }

        private async Task<object> GetAverageFlightOccupancy()
        {
            var fiveMonthsAgo = DateTime.UtcNow.AddMonths(-5);
            var flights = await _context.Flights
            .Include(f => f.Aircraft)
            .Where(f => f.DepartureTime >= fiveMonthsAgo)
            .ToListAsync();

            var monthOccupancy = new Dictionary<string, List<double>>();

            foreach (var flight in flights)
            {
            var bookings = await _context.Bookings
                .Where(b => b.FlightId == flight.Id)
                .ToListAsync();

            int occupiedSeats = 0;
            foreach (var booking in bookings)
            {
                if (!string.IsNullOrEmpty(booking.SeatNumber))
                {
                var seatMatches = System.Text.RegularExpressions.Regex.Matches(booking.SeatNumber, @"\d{1,2}[A-H]");
                occupiedSeats += seatMatches.Count;
                }
            }

            var seatingConfigs = await _context.SeatingConfigs
                .Where(sc => sc.AircraftId == flight.AircraftId)
                .ToListAsync();

            int availableSeats = seatingConfigs.Sum(sc => sc.RowCount * sc.SeatsPerRow);

            if (availableSeats > 0)
            {
                var monthKey = flight.DepartureTime.ToString("MMM");
                if (!monthOccupancy.ContainsKey(monthKey))
                monthOccupancy[monthKey] = new List<double>();

                monthOccupancy[monthKey].Add((double)occupiedSeats / availableSeats * 100);
            }
            }

            // Get last 5 months in order
            var result = new List<object>();
            for (int i = 4; i >= 0; i--)
            {
            var dt = DateTime.UtcNow.AddMonths(-i);
            var key = dt.ToString("MMM");
            double occupancy = 0;
            if (monthOccupancy.ContainsKey(key) && monthOccupancy[key].Count > 0)
                occupancy = Math.Round(monthOccupancy[key].Average(), 2);

            result.Add(new { month = key, occupancy = occupancy });
            }

            return result;
        }


        private async Task<List<object>> GetCancelledFlightPercentage()
        {
            var result = new List<object>();
            for (int i = 4; i >= 0; i--)
            {
            var dt = DateTime.UtcNow.AddMonths(-i);
            var month = dt.Month;
            var year = dt.Year;
            var monthName = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month);

            var totalFlights = await _context.Flights
                .CountAsync(f => f.DepartureTime.Year == year && f.DepartureTime.Month == month);
            var cancelledFlights = await _context.Flights
                .CountAsync(f => f.DepartureTime.Year == year && f.DepartureTime.Month == month && f.Status == FlightStatus.Cancelled);

            decimal percentage = 0;
            if (totalFlights > 0)
                percentage = Math.Round((decimal)cancelledFlights / totalFlights * 100, 2);

            result.Add(new { month = monthName, percentage = percentage });
            }
            return result;
        }

        private async Task<object> GetNumberOfBookingsPerMonth()
        {
            var bookings = await _context.Bookings
                .GroupBy(b => new { b.BookingTime.Year, b.BookingTime.Month })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Count = g.Count()
                })
                .OrderByDescending(g => g.Year)
                .ThenByDescending(g => g.Month)
                .ToListAsync();

            return bookings;
        }

        [HttpGet("booking-trends/{year}/{month}")]
        public async Task<IActionResult> GetBookingTrendsByYearMonth(int year, int month)
        {
            var bookings = await _context.Bookings
                .Where(b => b.BookingTime.Year == year && b.BookingTime.Month == month)
                .ToListAsync();

            var weeks = new[] { "Week 1", "Week 2", "Week 3", "Week 4" };
            var bookingsByWeek = new int[4];

            foreach (var booking in bookings)
            {
                int day = booking.BookingTime.Day;
                int weekIndex = (day - 1) / 7;
                if (weekIndex > 3) weekIndex = 3;
                bookingsByWeek[weekIndex]++;
            }

            var result = new List<object>();
            for (int i = 0; i < 4; i++)
            {
                result.Add(new { week = weeks[i], bookings = bookingsByWeek[i] });
            }

            string key = $"{year}-{System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month)}";

            var response = new Dictionary<string, object>
            {
                { key, result }
            };

            return Ok(response);
        }

        private async Task<object> GetMostPopularDestinations()
        {
            var destinations = await _context.Flights
            .Where(f => f.ArrivalDestination != null)
            .Select(f => new
            {
                Destination = f.ArrivalDestination.AirportCode,
                FlightId = f.Id
            })
            .ToListAsync();

            var destinationPassengerCounts = new Dictionary<string, int>();

            foreach (var destGroup in destinations.GroupBy(d => d.Destination))
            {
            int passengerCount = 0;
            foreach (var flight in destGroup)
            {
                var bookings = await _context.Bookings
                .Where(b => b.FlightId == flight.FlightId)
                .ToListAsync();

                foreach (var booking in bookings)
                {
                if (!string.IsNullOrEmpty(booking.SeatNumber))
                {
                    // Count all seat codes in the SeatNumber string (e.g. "12A,13B")
                    var seatMatches = System.Text.RegularExpressions.Regex.Matches(booking.SeatNumber, @"\d{1,2}[A-H]");
                    passengerCount += seatMatches.Count;
                }
                }
            }
            destinationPassengerCounts[destGroup.Key] = passengerCount;
            }

            var result = destinationPassengerCounts
            .OrderByDescending(kvp => kvp.Value)
            .Take(5)
            .Select(kvp => new { Destination = kvp.Key, PassengerCount = kvp.Value })
            .ToList();

            return result;
        }

        private async Task<object> GetRouteRevenueStatistics()
        {
            var flights = await _context.Flights
                .Include(f => f.DepartureDestination)
                .Include(f => f.ArrivalDestination)
                .Include(f => f.Fares)
                .Include(f => f.Bookings)
                .ToListAsync();

            var routeGroups = flights
                .Where(f => f.DepartureDestination != null && f.ArrivalDestination != null)
                .GroupBy(f => $"{f.DepartureDestination.AirportCode} - {f.ArrivalDestination.AirportCode}");

            var result = new List<object>();

            foreach (var group in routeGroups)
            {
                decimal totalRevenue = 0;
                var faresForRoute = new List<Fares>();
                int economySeats = 0, businessSeats = 0, firstSeats = 0;

                foreach (var flight in group)
                {
                    if (flight.Fares != null)
                        faresForRoute.Add(flight.Fares);

                    if (flight.Bookings == null) continue;

                    foreach (var booking in flight.Bookings)
                    {
                        if (string.IsNullOrEmpty(booking.SeatNumber) || booking.Status != BookingStatus.Confirmed)
                            continue;

                        // Match all seat codes (e.g. 12A, 13B, etc.)
                        var seatMatches = System.Text.RegularExpressions.Regex.Matches(booking.SeatNumber, @"([EBF])(\d{1,2}[A-H])");
                        foreach (System.Text.RegularExpressions.Match match in seatMatches)
                        {
                            var seatClass = match.Groups[1].Value;
                            decimal price = 0;
                            if (flight.Fares != null)
                            {
                                if (seatClass == "E")
                                {
                                    price = (decimal)flight.Fares.EconomyPrice;
                                    economySeats++;
                                }
                                else if (seatClass == "B")
                                {
                                    price = (decimal)flight.Fares.BusinessPrice;
                                    businessSeats++;
                                }
                                else if (seatClass == "F")
                                {
                                    price = (decimal)flight.Fares.FirstClassPrice;
                                    firstSeats++;
                                }
                                totalRevenue += price;
                            }
                        }
                    }
                }

                var avgEconomy = faresForRoute.Count > 0 ? faresForRoute.Average(f => (decimal)f.EconomyPrice) : 0;
                var avgBusiness = faresForRoute.Count > 0 ? faresForRoute.Average(f => (decimal)f.BusinessPrice) : 0;
                var avgFirst = faresForRoute.Count > 0 ? faresForRoute.Average(f => (decimal)f.FirstClassPrice) : 0;

                result.Add(new
                {
                    route = group.Key,
                    revenue = totalRevenue,
                    avg_ticket_price = new
                    {
                        economy = avgEconomy,
                        business = avgBusiness,
                        first_class = avgFirst
                    }
                });
            }

            return result;
        }

        [HttpGet("")]
        public async Task<IActionResult> GetFlightStatisticsEndpoint()
        {
            var flightStatistics = await GetFlightStatistics();
            var busiestRoutes = await GetBusiestRoutes();
            var averageOccupancy = await GetAverageFlightOccupancy();
            var cancelledFlightPercentage = await GetCancelledFlightPercentage();
            var numberOfBookingsPerMonth = await GetNumberOfBookingsPerMonth();
            var mostPopularDestinations = await GetMostPopularDestinations();
            var routeRevenueStatistics = await GetRouteRevenueStatistics();

            return Ok(new
            {
                FlightStatistics = flightStatistics,
                BusiestRoutes = busiestRoutes,
                AverageOccupancy = averageOccupancy,
                CancelledFlightPercentage = cancelledFlightPercentage,
                NumberOfBookingsPerMonth = numberOfBookingsPerMonth,
                MostPopularDestinations = mostPopularDestinations,
                RouteRevenueStatistics = routeRevenueStatistics
            });
        }



    }
}