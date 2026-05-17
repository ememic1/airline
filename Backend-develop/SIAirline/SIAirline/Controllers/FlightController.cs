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
    public class FlightController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IFlightNotificationService _notificationService;

        public FlightController(
            ApplicationDbContext context,
            IFlightNotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        // GET: api/Flight
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Flight>>> GetFlights(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            // Validate page parameters
            if (pageNumber < 1)
            {
                pageNumber = 1;
            }

            if (pageSize < 1 || pageSize > 100) // Limiting max page size
            {
                pageSize = 10; // Default to 10 if invalid
            }

            // Get total count for pagination metadata
            int totalCount = await _context.Flights.CountAsync();

            // Get paginated data
            var flights = await _context.Flights
                .Include(f => f.Aircraft)
                .Include(f => f.DepartureDestination)
                .Include(f => f.ArrivalDestination)
                .Include(f => f.Fares) // Include the Fares relationship
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Add pagination metadata to response headers
            Response.Headers.Append("X-Total-Count", totalCount.ToString());
            Response.Headers.Append("X-Total-Pages", ((int)Math.Ceiling(totalCount / (double)pageSize)).ToString());
            Response.Headers.Append("X-Current-Page", pageNumber.ToString());
            Response.Headers.Append("X-Page-Size", pageSize.ToString());

            return flights;
        }

        // GET: api/Flight/instances
        [HttpGet("instances")]
        public async Task<ActionResult<IEnumerable<Flight>>> GetFlightInstances()
        {
            var flightInstances = await _context.Flights
                .Include(f => f.Aircraft)
                .Include(f => f.DepartureDestination)
                .Include(f => f.ArrivalDestination)
                .Include(f => f.Fares)
                .GroupBy(f => f.FlightNumber)
                .Select(g => g.OrderBy(f => f.Id).First())
                .ToListAsync();

            return flightInstances;
        }

        // GET: api/Flight/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Flight>> GetFlight(int id)
        {
            var flight = await _context.Flights
                .Include(f => f.Aircraft)
                .Include(f => f.DepartureDestination)
                .Include(f => f.ArrivalDestination)
                .Include(f => f.Fares) // Include the Fares relationship
                .FirstOrDefaultAsync(f => f.Id == id);

            if (flight == null)
            {
                return NotFound();
            }

            return flight;
        }

        private bool IsValidSchedule(string schedule)
        {
            if (string.IsNullOrEmpty(schedule))
            {
                return false; // Empty or null schedules are invalid
            }

            // Check if the first character is 'x'
            bool startsWithX = schedule[0] == 'x';
            string numberPart = startsWithX ? schedule.Substring(1) : schedule;

            // Validate the numeric part
            if (numberPart.Length == 0 || numberPart.Length > 7)
            {
                return false; // Numeric part must be between 1 and 7 characters
            }

            int? previousDigit = null;
            foreach (char c in numberPart)
            {
                if (c < '1' || c > '7')
                {
                    return false; // Only digits 1-7 are allowed
                }

                int currentDigit = c - '0';
                if (previousDigit.HasValue && currentDigit < previousDigit.Value)
                {
                    return false; // Digits must be strictly increasing
                }

                previousDigit = currentDigit;
            }

            return true;
        }


        // POST: api/Flight
        [HttpPost]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult<Flight>> CreateFlight(Flight flight)
        {
            // Validate Schedule format
            if (!IsValidSchedule(flight.Schedule))
            {
                return BadRequest("Invalid schedule format. Allowed formats: '123', 'x12', etc.");
            }
    	    
            // TODO: Popraviti tako da ne provjerava da li ima vec isti flight number nego da provjerava da li ima flight number sa istim danom polaska
            //       Ako ima onda ne moze da se doda novi flight sa istim flight number-om

            /*
            // Check if flight number already exists
            if (await _context.Flights.AnyAsync(f => f.FlightNumber == flight.FlightNumber))
            {
                return BadRequest($"Flight with flight number {flight.FlightNumber} already exists");
            }
            */

            // Validate foreign keys
            if (!await _context.Aircrafts.AnyAsync(a => a.Id == flight.AircraftId))
            {
                return BadRequest($"Aircraft with ID {flight.AircraftId} does not exist");
            }

            if (!await _context.Destinations.AnyAsync(d => d.Id == flight.DepartureDestinationId))
            {
                return BadRequest($"Departure destination with ID {flight.DepartureDestinationId} does not exist");
            }

            if (!await _context.Destinations.AnyAsync(d => d.Id == flight.ArrivalDestinationId))
            {
                return BadRequest($"Arrival destination with ID {flight.ArrivalDestinationId} does not exist");
            }

            /*  Unnecessary validation for FaresId as it is not a required field
            // Validate Fares exists
            if (!await _context.Fares.AnyAsync(fa => fa.Id == flight.FaresId))
            {
                return BadRequest($"Fares with ID {flight.FaresId} does not exist");
            }
            */

            // Validate numeric fields to ensure they are non-negative
            if (flight.Capacity < 0)
            {
                return BadRequest("Capacity cannot be negative.");
            }

            if (flight.AvailableSeats < 0)
            {
                return BadRequest("Available seats cannot be negative.");
            }

            // Ensure available seats do not exceed capacity
            if (flight.AvailableSeats > flight.Capacity)
            {
                return BadRequest("Available seats cannot exceed capacity.");
            }

            // Validate departureTime and arrivalTime
            if (flight.DepartureTime >= flight.ArrivalTime)
            {
                return BadRequest("Departure time must be earlier than arrival time.");
            }

            // Validate validFrom and validTo
            if (flight.ValidFrom >= flight.ValidTo)
            {
                return BadRequest("ValidFrom date must be earlier than ValidTo date.");
            }


            for (DateTime date = flight.ValidFrom.Date; date <= flight.ValidTo.Date; date = date.AddDays(1))
            {
                // Map DayOfWeek so that Monday=0, Tuesday=1, …, Sunday=6
                int dayIndex = ((int)date.DayOfWeek + 6) % 7;
                bool operates;

                if (flight.Schedule[0] == 'x')
                {
                    // By default, flight operates every day, except for those cancelled in the schedule.
                    operates = true;
                    for (int j = 1; j < flight.Schedule.Length; j++)
                    {
                        int cancelDay = flight.Schedule[j] - '1';
                        if (dayIndex == cancelDay)
                        {
                            operates = false;
                            break;
                        }
                    }
                }
                else
                {
                    // Flight only operates on days explicitly listed.
                    operates = false;
                    foreach (char c in flight.Schedule)
                    {
                        int operatingDay = c - '1';
                        if (dayIndex == operatingDay)
                        {
                            operates = true;
                            break;
                        }
                    }
                }

                if (operates)
                {
                    // Check if the flight already exists for this date
                    var existingFlight = await _context.Flights
                        .FirstOrDefaultAsync(f => f.FlightNumber == flight.FlightNumber &&
                                                  f.DepartureTime.Date == date.Date);
                    if (existingFlight != null)
                    {
                        // If a flight already exists with this flight number, skip creating a new one
                        continue;
                    }
                    // Create a new flight instance for the specific day by combining 
                    // the date with the original time-of-day components.
                    Flight instanceFlight = new Flight
                    {
                        AirlineId = flight.AirlineId,
                        AircraftId = flight.AircraftId,
                        FlightNumber = flight.FlightNumber,
                        Schedule = flight.Schedule,
                        DepartureDestinationId = flight.DepartureDestinationId,
                        ArrivalDestinationId = flight.ArrivalDestinationId,
                        Capacity = flight.Capacity,
                        AvailableSeats = flight.AvailableSeats,
                        FaresId = flight.FaresId, // Use FaresId instead of direct price fields
                        Status = flight.Status,
                        ValidFrom = flight.ValidFrom,
                        ValidTo = flight.ValidTo,
                        DepartureTime = date.Date + flight.DepartureTime.TimeOfDay,
                        ArrivalTime = date.Date + flight.ArrivalTime.TimeOfDay
                    };

                    _context.Flights.Add(instanceFlight);
                }
            }

            await _context.SaveChangesAsync();

            // Return the newly created flight with its ID
            return CreatedAtAction(nameof(GetFlight), new { id = flight.Id }, flight);
        }

        // PATCH: api/Flight/cancel/schedule
        [HttpPatch("cancel/schedule")]
        public async Task<IActionResult> CancelFlightsBySchedule([FromBody] CancelFlightsRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!IsValidSchedule(request.Schedule))
            {
                return BadRequest("Invalid schedule format. Allowed formats: '123', 'x12', etc.");
            }

            if (request.CancelFrom >= request.CancelTo)
            {
                return BadRequest("CancelFrom date must be earlier than CancelTo date.");
            }

            if (request.CancelFrom < DateTime.UtcNow)
            {
                return BadRequest("CancelFrom date must be in the future.");
            }

            // Parse the schedule string to determine which days of the week are affected
            var scheduleDays = request.Schedule.Select(c => int.Parse(c.ToString())).ToList();

            // Find all flights with the matching flight number
            var matchingFlights = await _context.Flights
                .Where(f => f.FlightNumber == request.FlightNumber)
                .ToListAsync();

            if (matchingFlights.Count == 0)
            {
                return NotFound($"No flights found with flight number {request.FlightNumber}");
            }

            var validFromDate = matchingFlights.ElementAt(0).ValidFrom;
            var validToDate = matchingFlights.ElementAt(0).ValidTo;

            // Check if the cancellation dates are within the valid range
            if (request.CancelFrom < validFromDate || request.CancelTo > validToDate)
            {
                return BadRequest($"Cancellation dates must be within the valid range: {validFromDate} to {validToDate}");
            }

            int cancelledCount = 0;
            var cancelledFlights = new List<int>();

            foreach (var flight in matchingFlights)
            {
                // Check if the flight is within the cancellation date range
                if (flight.DepartureTime >= request.CancelFrom && flight.DepartureTime <= request.CancelTo)
                {
                    // Get the day of week as a number (1 = Monday, 7 = Sunday)
                    int dayOfWeek = (int)flight.DepartureTime.DayOfWeek;
                    // Convert from .NET's Sunday = 0 to our format where Sunday = 7
                    dayOfWeek = dayOfWeek == 0 ? 7 : dayOfWeek;

                    // Check if this flight operates on the specified days of the week
                    if (scheduleDays.Contains(dayOfWeek))
                    {
                        if (flight.Status != FlightStatus.Cancelled)
                        {
                            flight.Status = FlightStatus.Cancelled;
                            cancelledFlights.Add(flight.Id);
                            cancelledCount++;
                        }
                    }
                }
            }

            await _context.SaveChangesAsync();

            foreach (var flightId in cancelledFlights)
            {
                await _notificationService.NotifyFlightCancellationAsync(flightId);
            }

            return Ok(new { message = $"{cancelledCount} flights have been cancelled successfully." });
        }

        // PATCH: api/Flight/cancel/flightID
        [HttpPatch("cancel/{id}")]
        public async Task<IActionResult> CancelFlight(int id)
        {
            var flight = await _context.Flights.FindAsync(id);
            if (flight == null)
            {
                return NotFound();
            }

            var oldStatus = flight.Status;
            flight.Status = FlightStatus.Cancelled;
            await _context.SaveChangesAsync();

            // Notify customers
            await _notificationService.NotifyFlightStatusChangeAsync(id, oldStatus, FlightStatus.Cancelled);

            return NoContent();
        }

        // GET: api/Flight/Days/1
        [HttpGet("Days/{id}")]
        public async Task<ActionResult<bool[]>> GetFlightDays(int id)
        {
            var flight = await _context.Flights
                .Include(f => f.Aircraft)
                .Include(f => f.DepartureDestination)
                .Include(f => f.ArrivalDestination)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (flight == null)
            {
                return NotFound();
            }

            //flight.Schedule
            bool[] daysOfWeek = new bool[7];
            if (flight.Schedule[0] == 'x')
            {
                for (int i = 0; i < 7; i++)
                {
                    daysOfWeek[i] = true;
                }
                foreach (char character in flight.Schedule)
                {
                    if (character != 'x')
                        daysOfWeek[character - '1'] = false;
                }
            }
            else
            {
                foreach (char character in flight.Schedule)
                {
                    daysOfWeek[character - '1'] = true;
                }
            }
            return daysOfWeek;
        }

        public class CancelFlightsRequest
        {
            [Required]
            public string FlightNumber { get; set; }

            [Required]
            public string Schedule { get; set; }

            [Required]
            public DateTime CancelFrom { get; set; }

            [Required]
            public DateTime CancelTo { get; set; }
        }
    }
}