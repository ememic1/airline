using Microsoft.AspNetCore.Mvc;
using SIAirline.Models;
using Microsoft.EntityFrameworkCore;
using SIAirline.Data;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using System.Diagnostics.Eventing.Reader;
using SIAirline.Services.Interfaces;

namespace SIAirline.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<BookingController> _logger;
        private readonly ILoyaltyService _loyaltyService;

        public BookingController(
            ApplicationDbContext context,
            IEmailService emailService,
            IOptions<EmailSettings> emailSettings,
            ILogger<BookingController> logger,
            ILoyaltyService loyaltyService)
        {
            _context = context;
            _emailService = emailService;
            _emailSettings = emailSettings.Value;
            _logger = logger;
            _loyaltyService = loyaltyService;
        }

        private int GetSeatCount(string seatNumber)
        {
            if (string.IsNullOrEmpty(seatNumber) || seatNumber.Length < 2) return 0;

            string remaining = seatNumber.Substring(1); int count = 0;

            int i = 0;

            while (i < remaining.Length)
            {
                int j = i;
                while (j < remaining.Length && char.IsDigit(remaining[j]))
                {
                    j++;
                }
                if (j < remaining.Length && char.IsLetter(remaining[j]))
                {
                    count++; i = j + 1;
                }
                else
                {
                    break;
                }
            }
            return count;
        }

        private List<ParsedPassengerInfo> ParseReservationInfo(string seatString, string namesString)
        {
            var parsedList = new List<ParsedPassengerInfo>();

            var parsedNames = namesString
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(name => name.Trim())
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .ToList();

            parsedNames = parsedNames.Where(name => !string.IsNullOrWhiteSpace(name)).ToList();


            var parsedSeats = new List<string>();

            string seatsSubstring = seatString.Substring(1);

            var seatPattern = @"\d{1,2}[A-H]";
            var seatMatches = Regex.Matches(seatsSubstring, seatPattern, RegexOptions.IgnoreCase);

            foreach (Match match in seatMatches)
            {
                parsedSeats.Add(match.Value);
            }



            if (parsedNames.Count != parsedSeats.Count)
            {
                throw new ArgumentException($"Mismatch between number of parsed names ({parsedNames.Count}) and seats ({parsedSeats.Count}) for inputs. Cannot reliably pair. Names: '{namesString}', Seats: '{seatString}'. Returning empty list.");
            }

            for (int i = 0; i < parsedNames.Count; i++)
            {
                parsedList.Add(new ParsedPassengerInfo
                {
                    CombinedName = parsedNames[i],
                    SeatDesignation = parsedSeats[i]
                });
            }

            return parsedList;
        }

        private bool HasValidSeatingOptions(int availableSeats, string seatNumber, int seatCount)
        {
            var seatFormatValid = Regex.IsMatch(seatNumber ?? "", @"^[EBF]([0-9]{1,2}[A-H])+$");
            if (!string.IsNullOrEmpty(seatNumber) && !seatFormatValid)
                throw new ArgumentException("Seat number format is invalid");
            else if (seatCount <= 0 && !string.IsNullOrEmpty(seatNumber))
                throw new ArgumentException("Invalid seat number format or count");
            else if (seatCount == 0 && string.IsNullOrEmpty(seatNumber))
                throw new ArgumentException("Seat number is required.");
            else if (seatCount > 5)
                throw new ArgumentException("Cannot book more than 5 seats at a time");
            else if (availableSeats < seatCount)
                throw new ArgumentException("Not enough available seats on this flight");

            return true;
        }


        [HttpPost]
        public async Task<IActionResult> CreateBooking([FromBody] BookingCreateDto bookingDto)
        {
            var flight = await _context.Flights
                .Include(f => f.DepartureDestination)
                .Include(f => f.ArrivalDestination)
                .Include(f => f.Fares) // Include the Fares relationship to get price information
                .FirstOrDefaultAsync(f => f.Id == bookingDto.FlightId);

            if (flight == null)
                return NotFound("Flight not found");

            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == bookingDto.CustomerId);
            if (customer == null)
                return NotFound("Customer not found");


            string seatNumber = bookingDto.SeatNumber;
            int seatCount = GetSeatCount(seatNumber);


            bool hasValidSeatingOptions = false;
            try
            {
                hasValidSeatingOptions = HasValidSeatingOptions(flight.AvailableSeats, seatNumber, seatCount);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }

            var derivedSeatClass = SeatClass.Economy;
            if (!string.IsNullOrEmpty(bookingDto.SeatNumber))
            {
                derivedSeatClass = bookingDto.SeatNumber[0] switch
                {
                    'E' => SeatClass.Economy,
                    'B' => SeatClass.Business,
                    'F' => SeatClass.First,
                    _ => SeatClass.Economy,
                };
            }

            var priceEmail = flight.Fares.EconomyPrice; // Get price from Fares model
            if (!string.IsNullOrEmpty(bookingDto.SeatNumber))
            {
                priceEmail = bookingDto.SeatNumber[0] switch
                {
                    'E' => flight.Fares.EconomyPrice,
                    'B' => flight.Fares.BusinessPrice,
                    'F' => flight.Fares.FirstClassPrice,
                    _ => flight.Fares.EconomyPrice,
                };
            }


            var booking = new Booking
            {
                FlightId = bookingDto.FlightId,
                CustomerId = bookingDto.CustomerId,
                SeatClass = derivedSeatClass,
                SeatNumber = bookingDto.SeatNumber,
                BookingTime = DateTime.UtcNow,
                Status = BookingStatus.Confirmed,
                ExtraReservations = bookingDto.ExtraReservations,
                Flight = flight,
                Customer = customer
            };

            flight.AvailableSeats -= seatCount;

            var reservationsEmail = booking.ExtraReservations;

            List<ParsedPassengerInfo> passengers;

            try
            {
                passengers = ParseReservationInfo(seatNumber, reservationsEmail);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error while parsing ExtraReservations: {ex.Message}");
            }

            var emailBookingDetails = new BookingDetails
            {
                BookingReference = $"SI{booking.Id:D6}",
                FlightNumber = flight.FlightNumber ?? "N/A",
                TravelClass = booking.SeatClass.ToString(),
                DepartureAirportCode = flight.DepartureDestination?.AirportCode ?? "N/A",
                DepartureAirportName = flight.DepartureDestination?.Name ?? "N/A",
                DepartureTime = flight.DepartureTime,
                ArrivalAirportCode = flight.ArrivalDestination?.AirportCode ?? "N/A",
                ArrivalAirportName = flight.ArrivalDestination?.Name ?? "N/A",
                ArrivalTime = flight.ArrivalTime,
                TotalPrice = (decimal)(priceEmail * seatCount),
                Currency = "EUR",
                Passengers = passengers,
                PrimaryPassengerName = customer.FirstName
            };

            var frontendBaseUrl = _emailSettings.FrontendBaseUrl?.TrimEnd('/');
            var manageBookingPath = "/manage-booking";
            var manageBookingUrl = $"{frontendBaseUrl}{manageBookingPath}/{emailBookingDetails.BookingReference}";

            // Even if email sending fails, add booking 
            try
            {
                await _emailService.SendBookingConfirmationEmailAsync(
                    customer.Email,
                    emailBookingDetails,
                    manageBookingUrl
                );
            }
            catch (Exception ex)
            {
                // Add better error-handling (specific exceptions)
                _logger.LogError($"Exception in email service: {ex.Message}");
            }




            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            double loyaltyPointsEarned = Math.Round(0.1 * (priceEmail * seatCount), 2);
            await _loyaltyService.AddPointsAsync(customer.Id, loyaltyPointsEarned);
            // await _loyaltyService.IncrementBookingCountAsync(customer.Id); Sadrzano u AddPointsAsync

            customer.LoyaltyPoints += loyaltyPointsEarned; // STARO NE ZNAM TREBAL

            return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, new BookingDto
            {
                Id = booking.Id,
                SeatNumber = booking.SeatNumber,
                SeatClass = booking.SeatClass.ToString(),
                BookingTime = booking.BookingTime,
                Status = booking.Status.ToString(),
                ExtraReservations = booking.ExtraReservations,
                FlightId = booking.FlightId,
                CustomerId = booking.CustomerId
            });
        }

        // Endpoint to retrieve a single booking by id
        [HttpGet("{id}")]
        public async Task<ActionResult<Booking>> GetBooking(int id)
        {
            var bookingDto = await _context.Bookings
                    .AsNoTracking()
                    .Include(b => b.Flight)
                        .ThenInclude(f => f.Fares)
                    .Include(b => b.Customer)
                    .Where(b => b.Id == id)
                    .Select(b => new BookingDetailDto
                    {
                        Id = b.Id,
                        BookingTime = b.BookingTime,
                        SeatNumber = b.SeatNumber,
                        SeatClass = b.SeatClass.ToString(),
                        Status = b.Status.ToString(),
                        ExtraReservations = b.ExtraReservations,
                        Flight = b.Flight == null ? null : new BookingFlightInfoDto
                        {
                            Id = b.Flight.Id,
                            FlightNumber = b.Flight.FlightNumber,
                            DepartureTime = b.Flight.DepartureTime,
                            ArrivalTime = b.Flight.ArrivalTime,
                            Fares = b.Flight.Fares == null ? null : new FareDto
                            {
                                Id = b.Flight.Fares.Id,
                                EconomyPrice = b.Flight.Fares.EconomyPrice,
                                BusinessPrice = b.Flight.Fares.BusinessPrice,
                                FirstClassPrice = b.Flight.Fares.FirstClassPrice
                            }
                        },
                        Customer = b.Customer == null ? null : new BookingCustomerInfoDto
                        {
                            Id = b.Customer.Id,
                            FirstName = b.Customer.FirstName,
                            LastName = b.Customer.LastName,
                            Email = b.Customer.Email
                        }
                    })
                    .FirstOrDefaultAsync();

            if (bookingDto == null)
                return NotFound();

            return Ok(bookingDto);
        }

        [HttpGet("customer/{customerId}/flight/{flightId}/discounts")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetCustomerDiscounts(int customerId, int flightId)
        {
            try
            {
                var discountInfo = await _loyaltyService.GetCustomerDiscountInfoAsync(customerId, flightId);
                return Ok(discountInfo);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving discount information for customer {customerId} and flight {flightId}: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving discount information.");
            }
        }

        [HttpGet("seats/{flightId}")]
        public async Task<IActionResult> GetSortedBookedSeatsByClass(int flightId)
        {
            var flightExists = await _context.Flights.AnyAsync(f => f.Id == flightId);
            if (!flightExists)
                return NotFound("Flight not found");

            var seatNumbers = await _context.Bookings
                .Where(b => b.FlightId == flightId && b.Status != BookingStatus.Canceled)
                .Select(b => b.SeatNumber)
                .ToListAsync();

            // Initialize class buckets
            List<string> economySeats = new();
            List<string> businessSeats = new();
            List<string> firstClassSeats = new();

            foreach (var seatStr in seatNumbers)
            {
                if (string.IsNullOrEmpty(seatStr) || seatStr.Length < 2)
                    continue;

                char seatClass = seatStr[0];
                string seats = seatStr.Substring(1);

                switch (seatClass)
                {
                    case 'E':
                        economySeats.Add(seats);
                        break;
                    case 'B':
                        businessSeats.Add(seats);
                        break;
                    case 'F':
                        firstClassSeats.Add(seats);
                        break;
                    default:
                        // Invalid class, ignore
                        break;
                }
            }

            // Return the three seat groups as strings
            var result = new List<string>
    {
        string.Join("", economySeats),
        string.Join("", businessSeats),
        string.Join("", firstClassSeats)
    };

            return Ok(result);
        }

        [HttpPatch("{id}/cancel")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CancelBooking(int id)
        {
            var booking = await _context.Bookings
                                        .Include(b => b.Flight)
                                        .Include(b => b.Customer)
                                        .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
            {
                return NotFound($"Booking with ID {id} not found.");
            }

            if (booking.Flight == null)
            {
                return BadRequest($"Flight associated with booking ID {id} not found. Cannot update available seats.");
            }

            if (booking.Status == BookingStatus.Canceled)
            {
                return NoContent();
            }

            int seatsToRestore = 0;
            if (!string.IsNullOrEmpty(booking.SeatNumber))
            {
                try
                {
                    seatsToRestore = GetSeatCount(booking.SeatNumber);
                }
                catch (Exception ex)
                {
                    return BadRequest($"Could not determine the number of seats to restore for booking {id}.");
                }
            }

            booking.Status = BookingStatus.Canceled;
            booking.Flight.AvailableSeats += seatsToRestore;

            // Fetch the corresponding fare based on FaresId and SeatClass
            var fare = await _context.Fares
                                     .FirstOrDefaultAsync(f =>
                                         f.Id == booking.Flight.FaresId);

            if (fare != null && booking.Customer != null)
            {
                double price = 0;
                if (booking.SeatClass == SeatClass.Economy)
                {
                    price = fare.EconomyPrice;
                }
                else if (booking.SeatClass == SeatClass.Business)
                {
                    price = fare.BusinessPrice;
                }
                else if (booking.SeatClass == SeatClass.First)
                {
                    price = fare.FirstClassPrice;
                }
                double pointsToSubtract = Math.Round(0.1 * (price * seatsToRestore), 2);
                await _loyaltyService.RemovePointsAsync(booking.Customer.Id, pointsToSubtract);
                // await _loyaltyService.DecrementBookingCountAsync(booking.Customer.Id); // Sadrzano u RemovePointsAsync

                // OPET STARO NE ZNAM TREBAL
                booking.Customer.LoyaltyPoints = Math.Max(0, booking.Customer.LoyaltyPoints - pointsToSubtract);
            }


            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "A database error occurred while canceling the booking.");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while canceling the booking.");
            }


            return NoContent();
        }

        [HttpPatch("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ModifyBookingFlight(int id, [FromBody] ModifyBookingDto modifyDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
            {
                return NotFound($"Booking with ID {id} not found.");
            }

            if (booking.FlightId == modifyDto.NewFlightId)
            {
                return BadRequest("The new Flight ID is the same as the current Flight ID.");
            }

            var newFlight = await _context.Flights.FindAsync(modifyDto.NewFlightId);
            if (newFlight == null)
            {
                return BadRequest($"The specified new Flight with ID {modifyDto.NewFlightId} does not exist.");
            }

            var oldFlightId = booking.FlightId;
            var oldFlightExists = await _context.Flights.AnyAsync(f => f.Id == oldFlightId);
            if (!oldFlightExists)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Data inconsistency detected. Cannot modify booking.");
            }

            if (booking.Status == BookingStatus.Canceled)
            {
                return BadRequest($"Cannot modify the flight for a booking with status '{booking.Status}'.");
            }

            int seatsNeeded = 0;
            if (!string.IsNullOrEmpty(booking.SeatNumber))
            {
                try
                {
                    seatsNeeded = GetSeatCount(booking.SeatNumber);
                }
                catch (Exception ex)
                {
                    return BadRequest($"Could not determine the number of seats needed for booking {id}.");
                }
            }
            else
            {
                seatsNeeded = 1;
            }

            if (newFlight.AvailableSeats < seatsNeeded)
            {
                return BadRequest($"The new flight (ID: {newFlight.Id}) does not have enough available seats ({newFlight.AvailableSeats} available, {seatsNeeded} needed).");
            }

            var oldFlight = await _context.Flights.FindAsync(oldFlightId);
            if (oldFlight == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Could not find the original flight to update seat counts.");
            }

            oldFlight.AvailableSeats += seatsNeeded;
            newFlight.AvailableSeats -= seatsNeeded;

            booking.FlightId = modifyDto.NewFlightId;

            _context.Entry(booking).State = EntityState.Modified;
            _context.Entry(oldFlight).State = EntityState.Modified;
            _context.Entry(newFlight).State = EntityState.Modified;


            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return StatusCode(StatusCodes.Status409Conflict, "A concurrency conflict occurred. Please try again.");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while saving the booking modification.");
            }

            return NoContent();
        }

        [HttpGet("{bookingId}/export-ics")]
        public async Task<IActionResult> ExportFlightToIcs(int bookingId)
        {
            var booking = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.DepartureDestination)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.ArrivalDestination)
                .FirstOrDefaultAsync(b => b.Id == bookingId);

            if (booking == null)
                return NotFound("Booking not found.");

            var flight = booking.Flight;
            var customer = booking.Customer;
            var departure = flight.DepartureDestination;
            var arrival = flight.ArrivalDestination;

            // Create a friendly flight name
            var flightName = $"{flight.FlightNumber}: {departure.CityCode} → {arrival.CityCode}";
            var location = $"{departure.Name} Airport ({departure.AirportCode})";

            var icsContent = $@"BEGIN:VCALENDAR
VERSION:2.0
PRODID:-//YourApp//AirlineBooking//EN
BEGIN:VEVENT
UID:{Guid.NewGuid()}
DTSTAMP:{DateTime.UtcNow:yyyyMMddTHHmmssZ}
DTSTART:{flight.DepartureTime:yyyyMMddTHHmmss}
DTEND:{flight.ArrivalTime:yyyyMMddTHHmmss}
SUMMARY:{flightName}
LOCATION:{location}
DESCRIPTION:Booking for {customer.FirstName} {customer.LastName}. Seat: {booking.SeatNumber}, Class: {booking.SeatClass}
END:VEVENT
END:VCALENDAR";

            var bytes = System.Text.Encoding.UTF8.GetBytes(icsContent);
            Response.Headers.Add("Content-Disposition", $"attachment; filename=flight-booking-{flight.FlightNumber}.ics");
            return File(bytes, "text/calendar");
        }

    }
}