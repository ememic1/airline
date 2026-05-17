using SIAirline.Data;
using SIAirline.Controllers;
using Microsoft.EntityFrameworkCore;
using SIAirline.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Collections.Immutable;

namespace SIAirline.UnitTests.Controllers
{
    [TestFixture]
    public class AircraftControllerTests
    {
        private ApplicationDbContext _context;
        private AircraftController _controller;
        private readonly ImmutableList<Aircraft> _aircrafts;
        private readonly ImmutableList<SeatingConfig> _seatingConfigs;
        private readonly ImmutableList<Flight> _flights;

        public AircraftControllerTests() 
        {
            _aircrafts =
            [
                new Aircraft { Id = 1, Model = "F100", Description = "Fokker 100", RegistrationNumber = "U1AHI" },
                new Aircraft { Id = 2, Model = "B461", Description = "BAe 146-100 Pax", RegistrationNumber = "06G4G" },
                new Aircraft { Id = 3, Model = "B462", Description = "BAe 146-200 Pax", RegistrationNumber = "BWHB9" },
                new Aircraft { Id = 4, Model = "B461", Description = "BAe 146-300 Pax", RegistrationNumber = "LSK4A" },
                new Aircraft { Id = 5, Model = "E290", Description = "Embraer E190-E2", RegistrationNumber = "RJ1XI" }
,
            ];
            _seatingConfigs =
            [
                // Aircraft 1: Fokker 100 (Typical: ~100 seats, narrow body 2-3 or 3-2)
                new SeatingConfig { Id = 1,  AircraftId = 1,  SeatClass = SeatClass.Economy,  RowCount = 16, SeatsPerRow = 5 }, // ~80 seats (2-3 layout)
                new SeatingConfig { Id = 2,  AircraftId = 1,  SeatClass = SeatClass.Business, RowCount = 3,  SeatsPerRow = 4 }, // ~12 seats (2-2 layout)
                new SeatingConfig { Id = 3,  AircraftId = 1,  SeatClass = SeatClass.First,    RowCount = 1,  SeatsPerRow = 4 }, // ~4 seats (2-2 layout, limited space)

                // Aircraft 2: BAe 146-100 Pax (Typical: ~80-90 seats, narrow body 2-3 or 3-3)
                new SeatingConfig { Id = 4,  AircraftId = 2,  SeatClass = SeatClass.Economy,  RowCount = 12, SeatsPerRow = 6 }, // ~72 seats (3-3 layout)
                new SeatingConfig { Id = 5,  AircraftId = 2,  SeatClass = SeatClass.Business, RowCount = 2,  SeatsPerRow = 4 }, // ~8 seats (2-2 layout)
                new SeatingConfig { Id = 6,  AircraftId = 2,  SeatClass = SeatClass.First,    RowCount = 1,  SeatsPerRow = 4 }, // ~4 seats (2-2 layout)
            ];
            _flights =
            [
                new Flight
                {
                    Id = 1,
                    FlightNumber = "SI101",
                    AircraftId = 1,
                    DepartureDestinationId = 69,
                    ArrivalDestinationId = 102,
                    DepartureTime = new DateTime(2025, 11, 1, 8, 0, 0),
                    ArrivalTime = new DateTime(2025, 11, 1, 10, 45, 0),
                    Status = FlightStatus.Scheduled,
                    Schedule = "1234567", // Every day of the week
                    ValidFrom = new DateTime(2025, 11, 1),
                    ValidTo = new DateTime(2025, 11, 15),
                    EconomyPrice = 150.00f,
                    BusinessPrice = 300.00f,
                    FirstClassPrice = 500.00f,
                    Capacity = 328,
                    AvailableSeats = 328
                },
                new Flight
                {
                    Id = 2,
                    FlightNumber = "SI101",
                    AircraftId = 2,
                    DepartureDestinationId = 69,
                    ArrivalDestinationId = 102,
                    DepartureTime = new DateTime(2025, 11, 2, 8, 0, 0),
                    ArrivalTime = new DateTime(2025, 11, 2, 10, 45, 0),
                    Status = FlightStatus.Scheduled,
                    Schedule = "1234567", // Every day of the week
                    ValidFrom = new DateTime(2025, 11, 1),
                    ValidTo = new DateTime(2025, 11, 15),
                    EconomyPrice = 150.00f,
                    BusinessPrice = 300.00f,
                    FirstClassPrice = 500.00f,
                    Capacity = 328,
                    AvailableSeats = 328
                }
            ];
        }

        [SetUp]
        public void Setup()
        {
            // Unique in-memory DB name
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseInMemoryDatabase(databaseName: "si-test" + Guid.NewGuid().ToString())
                    .Options;

            _context = new ApplicationDbContext(options);

            // Seeding with aircrafts
            foreach (var aircraft in _aircrafts)
            {
                // Deep copy
                var copy = new Aircraft
                {
                    Id = aircraft.Id,
                    Model = aircraft.Model,
                    Description = aircraft.Description,
                    RegistrationNumber = aircraft.RegistrationNumber
                };
                _context.Aircrafts.Add(copy);
            }

            // Seeding with seating configs
            foreach (var seatingConfig in _seatingConfigs)
            {
                // Deep copy
                var copy = new SeatingConfig
                {
                    Id = seatingConfig.Id,
                    AircraftId = seatingConfig.AircraftId,
                    SeatClass = seatingConfig.SeatClass,
                    RowCount = seatingConfig.RowCount,
                    SeatsPerRow = seatingConfig.SeatsPerRow
                };
                _context.SeatingConfigs.Add(copy);
            }

            // Seeding with flights
            foreach (var flight in _flights)
            {
                // Deep copy
                var copy = new Flight
                {
                    Id = flight.Id,
                    FlightNumber = flight.FlightNumber,
                    AircraftId = flight.AircraftId,
                    DepartureDestinationId = flight.DepartureDestinationId,
                    ArrivalDestinationId = flight.ArrivalDestinationId,
                    DepartureTime = flight.DepartureTime,
                    ArrivalTime = flight.ArrivalTime,
                    Status = flight.Status,
                    Schedule = flight.Schedule, // Every day of the week
                    ValidFrom = flight.ValidFrom,
                    ValidTo = flight.ValidTo,
                    EconomyPrice = flight.EconomyPrice,
                    BusinessPrice = flight.BusinessPrice,
                    FirstClassPrice = flight.FirstClassPrice,
                    Capacity = flight.Capacity,
                    AvailableSeats = flight.AvailableSeats
                };
                _context.Flights.Add(copy);
            }
            
            _context.SaveChanges();

            // Initializing the controller
            _controller = new AircraftController(_context);

            // Gives access to Response/Request
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        #region GetAircraft(int id) method

        [Test]
        public async Task GetAircraft_ReturnsAircraft_WhenAircraftExists()
        {
            // Result
            var result = await _controller.GetAircraft(1);

            // Asserts
            Assert.IsInstanceOf<ActionResult<Aircraft>>(result);
            Assert.IsNotNull(result.Result, "Result is null");
            var okResult = result.Result as OkObjectResult;
            Assert.IsNotNull(okResult, "OkResult is null");
            var aircraft = okResult.Value as Aircraft;
            Assert.IsNotNull(aircraft, "Aircraft is null");
            Assert.That(aircraft.Id, Is.EqualTo(1));
            Assert.That(aircraft.RegistrationNumber, Is.EqualTo("U1AHI"));

        }

        [Test]
        public async Task GetAircraft_ReturnsNotFound_WhenAircraftDoesNotExist()
        {
            // Expected 
            var aircraftId = 10;
            var expectedErrorMessage = $"No aircraft found with ID: {aircraftId}";

            // Result
            var result = await _controller.GetAircraft(aircraftId);

            // Asserts
            Assert.IsInstanceOf<ActionResult<Aircraft>>(result);
            var notFoundResult = result.Result as NotFoundObjectResult;
            Assert.IsNotNull(notFoundResult, "NotFoundResult is null");
            var errorMessage = notFoundResult.Value;
            Assert.IsNotNull(errorMessage, "Error message is null");
            Assert.That(expectedErrorMessage, Is.EqualTo(errorMessage));
        }

        #endregion

        #region GetAircraft() method

        [Test]
        public async Task GetAircraft_ReturnsAllAircrafts_WhenAircraftsAvailable()
        {
            // Result
            var result = await _controller.GetAircraft();

            // Asserts
            Assert.IsInstanceOf<ActionResult<IEnumerable<Aircraft>>>(result, "Not instance of IEnumerable<Aircraft>");
            Assert.IsNotNull(result.Result, "Result is null");
            var okResult = result.Result as OkObjectResult;
            Assert.IsNotNull(okResult, "OkResult is null");
            var aircrafts = okResult.Value as List<Aircraft>;
            Assert.IsNotNull(aircrafts, "Aircrafts is null");
            Assert.That(aircrafts.Count, Is.EqualTo(_aircrafts.Count));
            Assert.That(aircrafts, Is.EquivalentTo(_aircrafts) // It's better to override Equals() and use that.
                .Using<Aircraft>((a, e) => a.Id == e.Id));
        }

        #endregion

        #region GetAircraftSeating

        [Test]
        public async Task GetAircraftSeating_ReturnsAllSeatings_WhenSeatingAvailable()
        {
            // Expected
            var aircraftId = 1;
            var expectedSeatingConfigs = _seatingConfigs.Where(seatingConfig => seatingConfig.AircraftId == aircraftId).ToList();

            // Result
            var result = await _controller.GetAircraftSeating(aircraftId);

            // Asserts
            Assert.IsInstanceOf<ActionResult<IEnumerable<SeatingConfig>>>(result, "Not instance of IEnumerable<SeatingConfig>");
            Assert.IsNotNull(result.Result, "Result is null");
            var okResult = result.Result as OkObjectResult;
            Assert.IsNotNull(okResult, "OkResult is null");
            var seatingConfigs = okResult.Value as List<SeatingConfig>;
            Assert.IsNotNull(seatingConfigs, "Seating configs is null");
            Assert.That(seatingConfigs.Count, Is.EqualTo(expectedSeatingConfigs.Count));
        }

        [Test]
        public async Task GetAircraftSeating_ReturnsBadRequest_WhenNoSeatingConfigs()
        {
            // Expected
            var aircraftId = 3;
            var expectedErrorMessage = "No seating configurations found for aircraft with ID: 3";

            // Result
            var result = await _controller.GetAircraftSeating(aircraftId);

            // Asserts
            Assert.IsInstanceOf<ActionResult<IEnumerable<SeatingConfig>>>(result, "Not instance of IEnumerable<SeatingConfig>");
            var notFoundResult = result.Result as NotFoundObjectResult;
            Assert.IsNotNull(notFoundResult, "NotFoundResult is null");
            var errorMessage = notFoundResult.Value;
            Assert.IsNotNull(errorMessage, "Error message is null");
            Assert.That(expectedErrorMessage, Is.EqualTo(errorMessage));
        }

        #endregion

        #region CreateAircraft method

        [Test]
        public async Task CreateAircraft_ReturnsCreatedAircraft_WhenValidRegistrationNumber()
        {
            var newAircraft = new Aircraft
            {
                Id = 10, // Valid ID number
                Model = "A318",
                Description = "Airbus A318",
                RegistrationNumber = "PQRTT"
            };

            // Result
            var result = await _controller.CreateAircraft(newAircraft);

            // Asserts
            Assert.IsInstanceOf<ActionResult<Aircraft>>(result);
            var createdAtActionResult = result.Result as CreatedAtActionResult;
            Assert.IsNotNull(createdAtActionResult, "CreatedAtActionResult is null");
            var aircraft = createdAtActionResult.Value as Aircraft;
            Assert.IsNotNull(aircraft, "Aircraft is null");
            Assert.That(aircraft, Is.EqualTo(newAircraft));
        }

        [Test]
        public async Task CreateAircraft_ReturnsBadRequest_WhenRegistrationNumberIsNotValid()
        {
            // Aircraft with the same registration number already exists
            var newAircraft = new Aircraft
            {
                Id = 10, // Valid ID
                Model = "A318",
                Description = "Airbus A318",
                RegistrationNumber = "U1AHI" // Already exists in the DB
            };

            // Expected
            var expectedErrorMessage = $"Aircraft with registration number {newAircraft.RegistrationNumber} already exists";

            // Result
            var result = await _controller.CreateAircraft(newAircraft);

            // Asserts
            Assert.IsInstanceOf<ActionResult<Aircraft>>(result);
            var badRequestResult = result.Result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult, "BadRequestResult is null");
            var errorMessage = badRequestResult.Value;
            Assert.IsNotNull(errorMessage, "Error message is null");
            Assert.That(expectedErrorMessage, Is.EqualTo(errorMessage));
        }

        // Not sure about this one!
        //public async Task CreateAircraft_ThrowsDatabaseException_WhenAircraftWithExistingID()
        //{

        //}

        #endregion

        #region UpdateAircraft method

        [Test]
        public async Task UpdateAircraft_ReturnsNoContent_WhenSuccessfulUpdate()
        {
            // Expected
            var aircraftId = 3; // Aircraft with this ID exists

            var aircraft = await _context.Aircrafts.FindAsync(aircraftId);
            Assert.IsNotNull(aircraft, "Getting aircraft returns null");

            // Changing the aircraft data
            aircraft.Model = "G010"; // Used to be "B462"
            aircraft.Description = "Fokker 700";  // Used to be "BAe 146-200 Pax"
            aircraft.RegistrationNumber = "H2A9I"; // Used to be "BWHB9"

            // Result
            var result = await _controller.UpdateAircraft(aircraftId, aircraft);

            // Asserts
            Assert.IsInstanceOf<ActionResult>(result);
            Assert.IsNotNull(result, "result is null");
            var noContentResult = result as NoContentResult;
            Assert.IsNotNull(noContentResult, "noContentResult is null");

            // Check if aircraft is still there
            var aircraftExists = await _context.Aircrafts.AnyAsync(a => a.Id == aircraftId);
            Assert.True(aircraftExists, "Aircraft doesn't exist but should");

            // Check if data is updated
            var updatedAircraft = await _context.Aircrafts.FindAsync(aircraftId);
            Assert.That(aircraft, Is.EqualTo(updatedAircraft));
        }

        [Test]
        public async Task UpdateAircraft_ReturnsBadRequest_WhenRegistrationNumberIsInvalid()
        {
            // Expected
            var aircraftId = 3; // Aircraft with this ID exists
            var faultyRegistrationNumber = "U1AHI"; // Already exists with aircraft with ID 1
            var expectedErrorMessage = $"Aircraft with registration number {faultyRegistrationNumber} already exists for a different aircraft";

            var aircraft = await _context.Aircrafts.FindAsync(aircraftId);
            Assert.IsNotNull(aircraft, "Getting aircraft returns null");
            var previousRegistrationNumber = aircraft.RegistrationNumber;

            // Changing the aircraft data
            aircraft.RegistrationNumber = faultyRegistrationNumber; 

            // Result
            var result = await _controller.UpdateAircraft(aircraftId, aircraft);

            // Asserts
            Assert.IsInstanceOf<ActionResult>(result);
            Assert.IsNotNull(result, "result is null");
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult, "badRequestResult is null");
            var errorMessage = badRequestResult.Value;
            Assert.IsNotNull(errorMessage, "Error message is null");
            Assert.That(expectedErrorMessage, Is.EqualTo(errorMessage));

            // Clear the context (because it's tracking changes)
            // This happens automatically upon request, since each HTTP request
            // will have a different context
            _context.ChangeTracker.Clear();

            // Check if data wasn't updated
            var notUpdatedAircraft = await _context.Aircrafts.FindAsync(aircraftId);
            Assert.That(notUpdatedAircraft!.RegistrationNumber, Is.EqualTo(previousRegistrationNumber));
        }

        #endregion

        #region DeleteAircraft method

        [Test]
        public async Task DeleteAircraft_ReturnsNoContent_WhenAircraftSucessfullyDeleted()
        {
            // Expected
            var aircraftId = 3; // Doesn't have any flights
            var expectedFlightsNumber = 0; // This aircraft is referenced by one flight

            // Ensure there are no flights
            var flightsNumber = await _context.Flights.CountAsync(f => f.AircraftId == aircraftId);
            Assert.That(expectedFlightsNumber, Is.EqualTo(flightsNumber));

            // Result
            var result = await _controller.DeleteAircraft(aircraftId);

            // Asserts
            Assert.IsInstanceOf<ActionResult>(result);
            Assert.IsNotNull(result, "result is null");
            var noContentResult = result as NoContentResult;
            Assert.IsNotNull(noContentResult, "noContentResult is null");

            // Check if aircraft is still there
            var aircraftExists = await _context.Aircrafts.AnyAsync(a => a.Id == aircraftId);
            Assert.False(aircraftExists, "Aircraft exist but shouldn't");
        }

        [Test]
        public async Task DeleteAircraft_ReturnsNotFound_WhenAircraftDoesNotExist()
        {
            // Expected
            var aircraftId = 10; // Aircraft with this ID doesn't exist
            var expectedFlightsNumber = 0; // This aircraft is referenced by one flight
            var expectedErrorMessage = $"Aircraft with ID {aircraftId} doesn't exist.";

            // Ensure there are no flights
            var flightsNumber = await _context.Flights.CountAsync(f => f.AircraftId == aircraftId);
            Assert.That(expectedFlightsNumber, Is.EqualTo(flightsNumber));

            // Result
            var result = await _controller.DeleteAircraft(aircraftId);

            // Asserts
            Assert.IsInstanceOf<ActionResult>(result);
            Assert.IsNotNull(result, "result is null");
            var notFoundResult = result as NotFoundObjectResult;
            Assert.IsNotNull(notFoundResult, "notFoundResult is null");
            var errorMessage = notFoundResult.Value;
            Assert.That(expectedErrorMessage, Is.EqualTo(errorMessage));
        }

        [Test]
        public async Task DeleteAircraft_ReturnsBadRequest_WhenAircraftReferencedInFlights()
        {
            // Expected
            var aircraftId = 1; 
            var expectedFlightsNumber = 1; // This aircraft is referenced by one flight
            var expectedErrorMessage = "Cannot delete aircraft as it is referenced by one or more flights";

            // Result
            var result = await _controller.DeleteAircraft(aircraftId);

            // Asserts
            Assert.IsInstanceOf<ActionResult>(result);
            Assert.IsNotNull(result, "result is null");
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult, "badRequestResult is null");
            var errorMessage = badRequestResult.Value;
            Assert.That(expectedErrorMessage, Is.EqualTo(errorMessage));

            // Check if aircraft is still there
            var aircraftExists = await _context.Aircrafts.AnyAsync(a => a.Id == aircraftId);
            Assert.True(aircraftExists, "Aircraft doesn't exist but should");

            // Check if flights are still there
            var flightsNumber = await _context.Flights.CountAsync(f => f.AircraftId == aircraftId);
            Assert.That(expectedFlightsNumber, Is.EqualTo(flightsNumber));
        }

        #endregion

        #region GetAircraftByModel method

        [Test]
        public async Task GetAircraftByModel_ReturnsListOfAircrafts_WhenModelExists()
        {
            // Expected
            var model = "B461"; // Aircraft 2 and 4 have this model
            var aircraftsWithSameModel = await _context.Aircrafts.Where(a => a.Model == model).ToListAsync();

            // Result
            var result = await _controller.GetAircraftByModel(model);

            // Asserts
            Assert.IsNotNull(result, "result is null");
            var okResult = result.Result as OkObjectResult;
            Assert.IsNotNull(okResult, "okResult is null");
            var aircrafts = okResult.Value;
            Assert.IsNotNull(aircrafts, "aircrafts is null");
            Assert.That(aircraftsWithSameModel, Is.EqualTo(aircrafts));
        }

        [Test]
        public async Task GetAircraftByModel_ReturnsNotFound_WhenModelDoesNotExist()
        {
            // Expected
            var model = "AAAA"; // No aircraft has this model
            var expectedNumberOfAircrafts = 0;
            var expectedErrorMessage = $"No aircraft found with model: {model}";

            // Ensure no aircraft with model "AAAA"
            var aircraftsWithModel = await _context.Aircrafts.Where(a => a.Model == model).ToListAsync();
            Assert.IsNotNull(aircraftsWithModel, "aircraftsWithModel is null");
            Assert.That(expectedNumberOfAircrafts, Is.EqualTo(aircraftsWithModel.Count));

            // Result
            var result = await _controller.GetAircraftByModel(model);

            // Asserts
            Assert.IsNotNull(result, "result is null");
            var notFoundResult = result.Result as NotFoundObjectResult;
            Assert.IsNotNull(notFoundResult, "notFoundResult is null");
            var errorMessage = notFoundResult.Value;
            Assert.IsNotNull(errorMessage, "errorMessage is null");
            Assert.That(expectedErrorMessage, Is.EqualTo(errorMessage));
        }

        #endregion

        // TODO: Exception handling testing

    }
}
