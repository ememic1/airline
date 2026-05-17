using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIAirline.Data;
using SIAirline.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SIAirline.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FaresController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FaresController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Fares
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Fares>>> GetFares(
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
            int totalCount = await _context.Fares.CountAsync();

            var fares = await _context.Fares
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var faresWithFlightNumbers = new List<object>();
            foreach (var fare in fares)
            {
                var flightNumbers = await _context.Flights
                    .Where(flight => flight.FaresId == fare.Id)
                    .Select(flight => flight.FlightNumber)
                    .Distinct()
                    .ToListAsync();

                faresWithFlightNumbers.Add(
                    new
                    {
                        Fare = fare,
                        FlightNumbers = flightNumbers
                    }
                );
            }

            Response.Headers.Append("X-Total-Count", totalCount.ToString());
            Response.Headers.Append("X-Total-Pages", ((int)Math.Ceiling(totalCount / (double)pageSize)).ToString());
            Response.Headers.Append("X-Current-Page", pageNumber.ToString());
            Response.Headers.Append("X-Page-Size", pageSize.ToString());

            return Ok(faresWithFlightNumbers);
        }

        // GET: api/Fares/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetFare(int id)
        {
            var fare = await _context.Fares.FindAsync(id);

            if (fare == null)
            {
                return NotFound();
            }

            var flightNumbers = await _context.Flights
                .Where(f => f.FaresId == id)
                .Select(f => f.FlightNumber)
                .Distinct()
                .ToListAsync();

            return Ok(new
            {
                Fare = fare,
                FlightNumbers = flightNumbers
            });
        }

        // POST: api/Fares
        [HttpPost]
        public async Task<ActionResult<Fares>> PostFare(Fares fare)
        {
            _context.Fares.Add(fare);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetFare), new { id = fare.Id }, fare);
        }

        // POST: api/Fares/Form
        [HttpPost("Form")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<object>> PostFareForFlights([FromBody] FareFormDTO fareFormDto)
        {
            // Validate the fare code
            if (string.IsNullOrWhiteSpace(fareFormDto.FareCode))
            {
                return BadRequest("Fare code is required.");
            }

            var existingFareCode = await _context.Fares
                .AnyAsync(f => f.FareCode == fareFormDto.FareCode);

            if (existingFareCode)
            {
                return Conflict($"Fare code {fareFormDto.FareCode} already exists.");
            }

            // Validate fare input values
            if (fareFormDto.EconomyPrice < 0)
            {
                return BadRequest("Economy price cannot be negative.");
            }

            if (fareFormDto.BusinessPrice < 0)
            {
                return BadRequest("Business price cannot be negative.");
            }

            if (fareFormDto.FirstClassPrice < 0)
            {
                return BadRequest("First class price cannot be negative.");
            }

            // Validate tier discounts if provided
            if (ValidateTierDiscounts(fareFormDto.BronzeTierDiscount, fareFormDto.SilverTierDiscount,
                fareFormDto.GoldTierDiscount, fareFormDto.PlatinumTierDiscount, fareFormDto.DiamondTierDiscount)
                is var validationResult && validationResult != null)
            {
                return BadRequest(validationResult);
            }

            if (fareFormDto.ValidFrom.Date >= fareFormDto.ValidTo.Date)
            {
                ModelState.AddModelError(nameof(Fares.ValidTo), "ValidTo date must be after ValidFrom date.");
                return BadRequest(ModelState);
            }

            // Get the airline from the provided airlineId
            var airline = await _context.Airlines.FindAsync(fareFormDto.AirlineId);
            if (airline == null)
            {
                return NotFound($"Airline with ID {fareFormDto.AirlineId} not found.");
            }

            string airlineIATA = airline.IATA;

            // Validate DTO - either Range or Destination can be specified, not both
            bool hasRange = fareFormDto.RangeFrom != 0 || fareFormDto.RangeTo != 0;
            bool hasDestination = fareFormDto.DestinationIdFrom != 0 || fareFormDto.DestinationIdTo != 0;

            if (hasRange && hasDestination)
            {
                return BadRequest("Cannot specify both range and destination. Please provide only one option.");
            }

            if (!hasRange && !hasDestination && (fareFormDto.SingleFlights == null || !fareFormDto.SingleFlights.Any()))
            {
                return BadRequest("Must specify either range, destination, or single flights.");
            }

            // Initialize list to store matching flights
            List<Flight> flightsToUpdate = new List<Flight>();

            // Process range flights
            if (hasRange)
            {
                if (fareFormDto.RangeFrom <= 0 || fareFormDto.RangeTo <= 0)
                {
                    return BadRequest("Range values must be positive numbers.");
                }

                if (fareFormDto.RangeFrom > fareFormDto.RangeTo)
                {
                    return BadRequest("RangeFrom must be less than or equal to RangeTo.");
                }

                // Find flights within the range
                for (int flightNum = fareFormDto.RangeFrom; flightNum <= fareFormDto.RangeTo; flightNum++)
                {
                    string flightNumber = $"{airlineIATA}-{flightNum}";
                    var flights = await _context.Flights
                        .Where(f => f.FlightNumber == flightNumber &&
                                    f.DepartureTime.Date >= fareFormDto.ValidFrom.Date &&
                                    f.DepartureTime.Date <= fareFormDto.ValidTo.Date &&
                                    f.FaresId == null) // Only include flights without existing fares
                        .ToListAsync();

                    flightsToUpdate.AddRange(flights);
                }
            }

            // Process destination flights
            if (hasDestination)
            {
                if (fareFormDto.DestinationIdFrom <= 0 || fareFormDto.DestinationIdTo <= 0)
                {
                    return BadRequest("Destination IDs must be positive numbers.");
                }

                if (fareFormDto.DestinationIdFrom == fareFormDto.DestinationIdTo)
                {
                    return BadRequest("DestinationIdFrom must be different from DestinationIdTo.");
                }

                // Find flights with destinations in the specified range
                var flights = await _context.Flights
                    .Where(f => f.DepartureDestinationId == fareFormDto.DestinationIdFrom &&
                                f.ArrivalDestinationId == fareFormDto.DestinationIdTo &&
                                f.FlightNumber.StartsWith(airlineIATA) &&
                                f.DepartureTime.Date >= fareFormDto.ValidFrom.Date &&
                                f.DepartureTime.Date <= fareFormDto.ValidTo.Date &&
                                f.FaresId == null) // Only include flights without existing fares
                    .ToListAsync();

                flightsToUpdate.AddRange(flights);
            }

            // Process single flights
            if (fareFormDto.SingleFlights != null && fareFormDto.SingleFlights.Any())
            {
                foreach (var flightNum in fareFormDto.SingleFlights)
                {
                    if (flightNum <= 0)
                    {
                        return BadRequest($"Flight number {flightNum} must be a positive number.");
                    }

                    string flightNumber = $"{airlineIATA}-{flightNum}";
                    var flights = await _context.Flights
                        .Where(f => f.FlightNumber == flightNumber &&
                                    f.DepartureTime.Date >= fareFormDto.ValidFrom.Date &&
                                    f.DepartureTime.Date <= fareFormDto.ValidTo.Date &&
                                    f.FaresId == null) // Only include flights without existing fares
                        .ToListAsync();

                    flightsToUpdate.AddRange(flights);
                }
            }

            // If no flights to update were found
            if (!flightsToUpdate.Any())
            {
                return NotFound("No eligible flights found matching the criteria or all matching flights already have fares assigned.");
            }

            // Create a new Fares object
            var newFare = new Fares
            {
                FareCode = fareFormDto.FareCode,
                EconomyPrice = fareFormDto.EconomyPrice,
                BusinessPrice = fareFormDto.BusinessPrice,
                FirstClassPrice = fareFormDto.FirstClassPrice,
                BronzeTierDiscount = fareFormDto.BronzeTierDiscount     / 100f ?? 0,
                SilverTierDiscount = fareFormDto.SilverTierDiscount     / 100f ?? 0,
                GoldTierDiscount = fareFormDto.GoldTierDiscount         / 100f ?? 0,
                PlatinumTierDiscount = fareFormDto.PlatinumTierDiscount / 100f ?? 0,
                DiamondTierDiscount = fareFormDto.DiamondTierDiscount   / 100f ?? 0,
                ValidFrom = fareFormDto.ValidFrom,
                ValidTo = fareFormDto.ValidTo
            };

            // Add the new fare
            _context.Fares.Add(newFare);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Log ex
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while saving the new fare.");
            }

            // Update all flights with the new fare ID
            foreach (var flight in flightsToUpdate)
            {
                flight.FaresId = newFare.Id;
            }

            // Save changes
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Log ex
                return StatusCode(StatusCodes.Status500InternalServerError, "Fare was created successfully, but an error occurred while updating associated flights.");
            }

            return CreatedAtAction(
                nameof(GetFare),
                new { id = newFare.Id },
                new
                {
                    Message = $"Successfully added fare to {flightsToUpdate.Count} flights.",
                    Fare = newFare,
                    UpdatedFlightsCount = flightsToUpdate.Count
                });
        }


        // POST: api/Fares/List
        [HttpPost("List")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<object>> PostFareForFlightNumberList([FromBody] FareFlightNumberListDTO fareFlightNumberListDto)
        {
            // Validate the fare code
            if (string.IsNullOrWhiteSpace(fareFlightNumberListDto.FareCode))
            {
                return BadRequest("Fare code is required.");
            }

            var existingFareCode = await _context.Fares
                .AnyAsync(f => f.FareCode == fareFlightNumberListDto.FareCode);

            if (existingFareCode)
            {
                return Conflict($"Fare code {fareFlightNumberListDto.FareCode} already exists.");
            }

            // Validate fare input values
            if (fareFlightNumberListDto.EconomyPrice < 0)
            {
                return BadRequest("Economy price cannot be negative.");
            }

            if (fareFlightNumberListDto.BusinessPrice < 0)
            {
                return BadRequest("Business price cannot be negative.");
            }

            if (fareFlightNumberListDto.FirstClassPrice < 0)
            {
                return BadRequest("First class price cannot be negative.");
            }

            // Validate tier discounts if provided
            if (ValidateTierDiscounts(fareFlightNumberListDto.BronzeTierDiscount, fareFlightNumberListDto.SilverTierDiscount,
                fareFlightNumberListDto.GoldTierDiscount, fareFlightNumberListDto.PlatinumTierDiscount, fareFlightNumberListDto.DiamondTierDiscount)
                is var validationResult && validationResult != null)
            {
                return BadRequest(validationResult);
            }

            if (fareFlightNumberListDto.ValidFrom.Date >= fareFlightNumberListDto.ValidTo.Date)
            {
                ModelState.AddModelError(nameof(Fares.ValidTo), "ValidTo date must be after ValidFrom date.");
                return BadRequest(ModelState);
            }

            // Validate flight numbers
            if (fareFlightNumberListDto.FlightNumbers == null || !fareFlightNumberListDto.FlightNumbers.Any())
            {
                return BadRequest("At least one flight number is required.");
            }

            foreach (var flightNumber in fareFlightNumberListDto.FlightNumbers)
            {
                if (string.IsNullOrWhiteSpace(flightNumber))
                {
                    return BadRequest("Flight number cannot be empty.");
                }
            }

            // Create a new Fares object
            var newFare = new Fares
            {
                FareCode = fareFlightNumberListDto.FareCode,
                EconomyPrice = fareFlightNumberListDto.EconomyPrice,
                BusinessPrice = fareFlightNumberListDto.BusinessPrice,
                FirstClassPrice = fareFlightNumberListDto.FirstClassPrice,
                BronzeTierDiscount = fareFlightNumberListDto.BronzeTierDiscount     / 100f ?? 0,
                SilverTierDiscount = fareFlightNumberListDto.SilverTierDiscount     / 100f ?? 0,
                GoldTierDiscount = fareFlightNumberListDto.GoldTierDiscount         / 100f ?? 0,
                PlatinumTierDiscount = fareFlightNumberListDto.PlatinumTierDiscount / 100f ?? 0,
                DiamondTierDiscount = fareFlightNumberListDto.DiamondTierDiscount   / 100f ?? 0,
                ValidFrom = fareFlightNumberListDto.ValidFrom,
                ValidTo = fareFlightNumberListDto.ValidTo
            };

            // Add the new fare
            _context.Fares.Add(newFare);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Log ex
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while saving the new fare.");
            }

            var flightNumbers = fareFlightNumberListDto.FlightNumbers;

            var flightsToUpdate = await _context.Flights
                .Where(f => flightNumbers.Contains(f.FlightNumber) &&
                            f.DepartureTime.Date >= fareFlightNumberListDto.ValidFrom.Date &&
                            f.DepartureTime.Date <= fareFlightNumberListDto.ValidTo.Date)
                .ToListAsync();

            // If no flights to update were found
            if (!flightsToUpdate.Any())
            {
                return NotFound("No eligible flights found matching the criteria or all matching flights already have fares assigned.");
            }

            // Update all flights with the new fare ID
            foreach (var flight in flightsToUpdate)
            {
                flight.FaresId = newFare.Id;
            }
            // Save changes
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Log ex
                return StatusCode(StatusCodes.Status500InternalServerError, "Fare was created successfully, but an error occurred while updating associated flights.");
            }

            return CreatedAtAction(
                nameof(GetFare),
                new { id = newFare.Id },
                new
                {
                    Message = $"Successfully added fare to {flightsToUpdate.Count} flights.",
                    Fare = newFare,
                    UpdatedFlightsCount = flightsToUpdate.Count
                });
        }



        // PUT: api/Fares/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PutFare(int id, [FromBody] FarePutDTO fareUpdate)
        {
            if (fareUpdate.EconomyPrice < 0)
            {
                return BadRequest("Economy price cannot be negative.");
            }

            if (fareUpdate.BusinessPrice < 0)
            {
                return BadRequest("Business price cannot be negative.");
            }

            if (fareUpdate.FirstClassPrice < 0)
            {
                return BadRequest("First class price cannot be negative.");
            }

            // Validate tier discounts
            if (ValidateTierDiscounts(fareUpdate.BronzeTierDiscount, fareUpdate.SilverTierDiscount,
                fareUpdate.GoldTierDiscount, fareUpdate.PlatinumTierDiscount, fareUpdate.DiamondTierDiscount)
                is var validationResult && validationResult != null)
            {
                return BadRequest(validationResult);
            }

            var existingFare = await _context.Fares.FindAsync(id);
            if (existingFare == null)
            {
                return NotFound();
            }
            
            
            existingFare.EconomyPrice           = fareUpdate.EconomyPrice                  ?? existingFare.EconomyPrice;
            existingFare.BusinessPrice          = fareUpdate.BusinessPrice                 ?? existingFare.BusinessPrice;
            existingFare.FirstClassPrice        = fareUpdate.FirstClassPrice               ?? existingFare.FirstClassPrice;
            existingFare.BronzeTierDiscount     = fareUpdate.BronzeTierDiscount     / 100f ?? existingFare.BronzeTierDiscount;
            existingFare.SilverTierDiscount     = fareUpdate.SilverTierDiscount     / 100f ?? existingFare.SilverTierDiscount;
            existingFare.GoldTierDiscount       = fareUpdate.GoldTierDiscount       / 100f ?? existingFare.GoldTierDiscount;
            existingFare.PlatinumTierDiscount   = fareUpdate.PlatinumTierDiscount   / 100f ?? existingFare.PlatinumTierDiscount;
            existingFare.DiamondTierDiscount    = fareUpdate.DiamondTierDiscount    / 100f ?? existingFare.DiamondTierDiscount;
        
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FareExists(id))
                {
                    return NotFound();
                }
                else
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while saving changes.");
                }
            }
            catch (DbUpdateException)
            {
                // Log ex
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while saving changes.");
            }

            return NoContent();
        }

        // Helper method to validate tier discounts
        private string? ValidateTierDiscounts(int? bronze, int? silver, int? gold, int? platinum, int? diamond)
        {
            var discounts = new[] { bronze, silver, gold, platinum, diamond };
            var tierNames = new[] { "Bronze", "Silver", "Gold", "Platinum", "Diamond" };
            var maxDiscounts = new[] { 10, 20, 30, 40, 50 }; // 10%, 20%, 30%, 40%, 50%

            for (int i = 0; i < discounts.Length; i++)
            {
                if (discounts[i].HasValue)
                {
                    if (discounts[i] < 0)
                    {
                        return $"{tierNames[i]} tier discount cannot be negative.";
                    }
                    if (discounts[i] > maxDiscounts[i])
                    {
                        return $"{tierNames[i]} tier discount cannot be greater than {maxDiscounts[i]:P0} ({maxDiscounts[i] * 100}%).";
                    }
                }
            }
            return null;
        }

        private bool FareExists(int id)
        {
            return _context.Fares.Any(e => e.Id == id);
        }

        // DELETE: api/Fares/{id}
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteFare(int id)
        {
            var fareToDelete = await _context.Fares.FindAsync(id);
            if (fareToDelete == null)
            {
                return NotFound();
            }

            // Find all flights associated with this fare and set FaresId to null
            var associatedFlights = await _context.Flights
                .Where(f => f.FaresId == id)
                .ToListAsync();

            if (associatedFlights.Any())
            {
                foreach (var flight in associatedFlights)
                {
                    flight.FaresId = null;
                }
                try
                {
                    await _context.SaveChangesAsync(); // Save changes to disassociate flights
                }
                catch (DbUpdateException)
                {
                    // Log ex
                    return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while disassociating flights from the fare.");
                }
            }

            // Now, remove the fare
            _context.Fares.Remove(fareToDelete);
            try
            {
                await _context.SaveChangesAsync(); // Save changes to delete the fare
            }
            catch (DbUpdateException)
            {
                // Log ex
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while deleting the fare.");
            }

            return NoContent();
        }
    }
}