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
    public class AirlineControllerTests
    {
        private ApplicationDbContext _context;
        private AirlineController _controller;
        private readonly ImmutableList<Airline> _airlines;  
        private readonly ImmutableList<Aircraft> _aircrafts;
        public AirlineControllerTests(){
            _airlines=[
                new Airline { Id = 1, IATA = "JU", ICAO = "ASL", Name ="Air Serbia" },
                new Airline { Id = 2, IATA = "OU", ICAO = "CTN", Name ="Croatia Airlines"} ,
                new Airline { Id = 3, IATA = "ZB", ICAO = "ABN", Name ="Air Albania"},
                new Airline { Id = 4, IATA = "FB", ICAO = "LZB", Name ="Bulgaria Air"} ,
                new Airline { Id = 5, IATA = "RO", ICAO = "ROT", Name ="TAROM" }
            ];
            _aircrafts =[
                new Aircraft { Id = 1, Model = "F100", Description = "Fokker 100", RegistrationNumber = "U1AHI" },
                new Aircraft { Id = 2, Model = "B461", Description = "BAe 146-100 Pax", RegistrationNumber = "06G4G" },
                new Aircraft { Id = 3, Model = "B462", Description = "BAe 146-200 Pax", RegistrationNumber = "BWHB9" },
                new Aircraft { Id = 4, Model = "B461", Description = "BAe 146-300 Pax", RegistrationNumber = "LSK4A" },
                new Aircraft { Id = 5, Model = "E290", Description = "Embraer E190-E2", RegistrationNumber = "RJ1XI" }
            ];
        }
        [SetUp]
        public void Setup(){
            // Unique in-memory DB name
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseInMemoryDatabase(databaseName: "si-test" + Guid.NewGuid()
                    .ToString())
                    .Options;
            _context = new ApplicationDbContext(options);
            // Seeding with Airlines
            foreach (var airline in _airlines){
                var copy = new Airline{
                    Id = airline.Id,
                    IATA = airline.IATA,
                    ICAO = airline.ICAO,
                    Name = airline.Name
                };
                _context.Airlines.Add(copy);
            }
            foreach (var aircraft in _aircrafts){
                var copy = new Aircraft{
                    Id = aircraft.Id,
                    Model = aircraft.Model,
                    Description = aircraft.Description,
                    RegistrationNumber = aircraft.RegistrationNumber,
                    AirlineId = 1
                };
                _context.Aircrafts.Add(copy);
            }
             _context.SaveChanges();
            // Initializing the controller
            _controller = new AirlineController(_context);
            // Gives access to Response/Request
            _controller.ControllerContext = new ControllerContext{ HttpContext = new DefaultHttpContext() };
        }
        [TearDown]
        public void TearDown(){
             _context.Dispose();
        }
        
        #region GetAirline(int id) method
        
        [Test]
        public async Task GetAirline_ReturnsAirline_WhenAirlineExists(){
            var result = await _controller.GetAirline(1);
            Assert.IsInstanceOf<ActionResult<Airline>>(result);
            Assert.IsNotNull(result.Value, "Value is null");
            var airline = result.Value;
            Assert.IsNotNull(airline, "Airline is a null");
            Assert.That(airline.Id, Is.EqualTo(1));
            Assert.That(airline.IATA, Is.EqualTo("JU"));
        }
        
        [Test]
        public async Task GetAirline_ReturnsAirline_WhenAirlineNotExists(){
            var airlineId=10;
            var expectedErrorMessage = $"No airline found with ID: {airlineId}";
            var result = await _controller.GetAirline(airlineId);
            Assert.IsInstanceOf<ActionResult<Airline>>(result);
            var notFoundResult = result.Result as NotFoundObjectResult;
            Assert.IsNotNull(notFoundResult, "NotFoundResult is null");
            var errorMessage = notFoundResult.Value;
            Assert.IsNotNull(errorMessage, "Error message is null");
            Assert.That(expectedErrorMessage, Is.EqualTo(errorMessage));
        }
        #endregion
        
        #region GetAirlines(int pageNumber, int pageSize)
        
        [Test]
        public async Task GetAirlines_ReturnsListOfAirlines_WhenAirlinesExist(){
            var result =  await _controller.GetAirlines(1,5);
            var expectedCount=5;
            var expectedMessage="Airline is a null";
            Assert.IsInstanceOf<ActionResult<IEnumerable<Airline>>>(result);
            var airlines=result.Value;
            Assert.IsNotNull(airlines, expectedMessage);
            Assert.That( airlines.Count(),Is.EqualTo(expectedCount));
        }
        
        [Test]
        public async Task GetAirlines_ReturnsCorrectPage(){
            var result = await _controller.GetAirlines(1, 3);
            var expectedCount=3;
            var airlines = result.Value;
            Assert.IsNotNull(airlines);
            Assert.That(airlines.Count(),Is.EqualTo(expectedCount));
        }
        
        [Test]
        public async Task GetAirlines_PageNumberLessThanOne_DefaultsToFirstPage(){
            var result = await _controller.GetAirlines(-20, 3);
            var expectedCount=3;
            var expectedName="Air Serbia";
            var airlines = result.Value;
            Assert.IsNotNull(airlines);
            Assert.That(airlines.Count(),Is.EqualTo(expectedCount));
            Assert.That(airlines.First().Name,Is.EqualTo(expectedName));
        }
        
        [Test]
        public async Task GetAirlines_PageSizeGreaterThanMax_DefaultsToTen(){
        var result = await _controller.GetAirlines(1, 200); 
        var expectedCount=5;
        var airlines = result.Value;
        Assert.IsNotNull(airlines);
        Assert.That(airlines.Count(),Is.EqualTo(expectedCount));
        }
        
        [Test]
        public async Task GetAirlines_PageSizeLessThanOne_DefaultsToTen(){
            var result = await _controller.GetAirlines(1,-20); 
            var expectedCount=5;
            var airlines = result.Value;
            Assert.IsNotNull(airlines);
            Assert.That(airlines.Count(),Is.EqualTo(expectedCount));
        }
        
        [Test]
        public async Task GetAirlines_ReturnsRemainingItemsOnLastPage(){
            var result = await _controller.GetAirlines(2, 3);
            var expectedCount=2;
            var airlines = result.Value;
            Assert.IsNotNull(airlines);
            Assert.That(airlines.Count(),Is.EqualTo(expectedCount));
        }
        
        [Test]
        public async Task GetAirlines_PageNumberExceedsTotalPages_ReturnsEmptyList(){
            var result = await _controller.GetAirlines(10, 3); 
            var expectedCount=0;
            var airlines = result.Value;
            Assert.IsNotNull(airlines);
            Assert.That(airlines.Count(),Is.EqualTo(expectedCount));
        }
        #endregion
        
        #region GetAirlineByIATA(string iata)
       
       [Test]
        public async Task GetAirlineByIATA_ReturnsAirline_WhenAirlineExists(){
            var result = await _controller.GetAirlineByIATA("JU");
            Assert.IsInstanceOf<ActionResult<Airline>>(result);
            Assert.IsNotNull(result.Value, "Value is null");
            var airline = result.Value;
            Assert.IsNotNull(airline, "Airline is a null");
            Assert.That(airline.Id, Is.EqualTo(1));
            Assert.That(airline.ICAO, Is.EqualTo("ASL"));
        }
        
        [Test]
        public async Task GetAirlineByIATA_ReturnsMessage_WhenAirlineNotExists(){
            var iataCode = "WI";
            var expectedErrorMessage = $"No airline found with IATA code: {iataCode}";
            var result = await _controller.GetAirlineByIATA(iataCode);
            Assert.IsInstanceOf<ActionResult<Airline>>(result);
            var notFoundResult = result.Result as NotFoundObjectResult;
            Assert.IsNotNull(notFoundResult, "NotFoundResult is null");
            var errorMessage = notFoundResult.Value;
            Assert.IsNotNull(errorMessage, "Error message is null");
            Assert.That(expectedErrorMessage, Is.EqualTo(errorMessage));
        }
        #endregion
        
        #region GetAirlineByICAO(string icao)
       
       [Test]
        public async Task GetAirlineByICAO_ReturnsAirline_WhenAirlineExists(){
            var result = await _controller.GetAirlineByICAO("ASL");
            Assert.IsInstanceOf<ActionResult<Airline>>(result);
            Assert.IsNotNull(result.Value, "Value is null");
            var airline = result.Value;
            Assert.IsNotNull(airline, "Airline is a null");
            Assert.That(airline.Id, Is.EqualTo(1));
            Assert.That(airline.ICAO, Is.EqualTo("ASL"));
        }
        
        [Test]
        public async Task GetAirlineByICAO_ReturnsMessage_WhenAirlineNotExists(){
            var ICAOCode = "WI";
            var expectedErrorMessage = $"No airline found with ICAO code: {ICAOCode}";
            var result = await _controller.GetAirlineByICAO(ICAOCode);
            Assert.IsInstanceOf<ActionResult<Airline>>(result);
            var notFoundResult = result.Result as NotFoundObjectResult;
            Assert.IsNotNull(notFoundResult, "NotFoundResult is null");
            var errorMessage = notFoundResult.Value;
            Assert.IsNotNull(errorMessage, "Error message is null");
            Assert.That(expectedErrorMessage, Is.EqualTo(errorMessage));
        }
        #endregion
        
        #region GetAirlineAircraft(int id)
        
        [Test]
        public async Task GetAirlineAircraft_ReturnsAircraftList_WhenAirlineExists()
        {
            var result = await _controller.GetAirlineAircraft(1);
            Assert.IsInstanceOf<ActionResult<IEnumerable<Aircraft>>>(result);
            var aircrafts = result.Value?.ToList();
            Assert.IsNotNull(aircrafts);
            Assert.That(aircrafts!.Count, Is.EqualTo(5));
            Assert.That(aircrafts[0].Model, Is.EqualTo("F100"));
        }
        
        [Test]
        public async Task GetAirlineAircraft_ReturnsEmptyList_WhenAirlineHasNoAircraft()
        {
            var result = await _controller.GetAirlineAircraft(2); 
            Assert.IsInstanceOf<ActionResult<IEnumerable<Aircraft>>>(result);
            var aircrafts = result.Value?.ToList();
            Assert.IsNotNull(aircrafts);
            Assert.That(aircrafts!.Count, Is.EqualTo(0));
        }
        
        [Test]
        public async Task GetAirlineAircraft_ReturnsNotFound_WhenAirlineDoesNotExist()
        {
            var result = await _controller.GetAirlineAircraft(999);
            var notFound = result.Result as NotFoundObjectResult;
            Assert.That(notFound, Is.Not.Null);
            Assert.That(notFound!.Value, Is.EqualTo("No airline found with ID: 999"));
        }
        #endregion
        
        #region CreateAirline(Airline airline)
        
        [Test]
        public async Task CreateAirline_ReturnsCreatedAirline_WhenValidRegistrationNumber(){
            var newAirline = new Airline { Id = 10, IATA = "XY", ICAO = "XYZ", Name = "Test Airline" };
            var result = await _controller.CreateAirline(newAirline);
            Assert.IsInstanceOf<ActionResult<Airline>>(result);
            var createdAtActionResult = result.Result as CreatedAtActionResult;
            Assert.IsNotNull(createdAtActionResult, "CreatedAtActionResult is null");
            var airline = createdAtActionResult.Value as Airline;
            Assert.IsNotNull(airline, "Airline is null");
            Assert.That(airline, Is.EqualTo(newAirline));
        }
        
        [Test]
        public async Task CreateAirline_ReturnsBadRequest_WhenIATAAlreadyExists(){
            var existingAirline = new Airline { IATA = "XY", ICAO = "ABC", Name = "Existing Airline" };
            _context.Airlines.Add(existingAirline);
            await _context.SaveChangesAsync();
            var newAirline = new Airline { IATA = "XY", ICAO = "XYZ", Name = "Test Airline" };
            var result = await _controller.CreateAirline(newAirline);
            var badRequest = result.Result as BadRequestObjectResult;
            Assert.IsNotNull(badRequest);
            Assert.That(badRequest.Value,Is.EqualTo($"Airline with IATA code {newAirline.IATA} already exists"));
        }
        
        [Test]
        public async Task CreateAircraft_ReturnsBadRequest_WhenICAOIsNotValid(){
            var existingAirline = new Airline { IATA = "ABC", ICAO = "XYZ", Name = "Existing Airline" };
            _context.Airlines.Add(existingAirline);
            await _context.SaveChangesAsync();
            var newAirline = new Airline { IATA = "XY", ICAO = "XYZ", Name = "Test Airline" };
            var result = await _controller.CreateAirline(newAirline);
            var badRequest = result.Result as BadRequestObjectResult;
            Assert.IsNotNull(badRequest);
            Assert.That(badRequest.Value,Is.EqualTo($"Airline with ICAO code {newAirline.ICAO} already exists"));
        }
        #endregion
        
        #region UpdateAirline(int id, Airline airline)
        
        [Test]
        public async Task UpdateAirline_ChangesExistingAirlineData(){
            var updatedAirline = new Airline{
                Id = 1,
                IATA = "JU",
                ICAO = "NEW",
                Name = "Updated Serbia"
            };
            var existingAirline = await _context.Airlines.FindAsync(1);
            if (existingAirline != null)
            {
                _context.Entry(existingAirline).State = EntityState.Detached;
            }            
            var result = await _controller.UpdateAirline(1, updatedAirline);
            Assert.IsInstanceOf<NoContentResult>(result);
            var airlineInDb = await _context.Airlines.FindAsync(1);
            Assert.IsNotNull(airlineInDb);
            Assert.That(airlineInDb!.Name, Is.EqualTo("Updated Serbia"));
            Assert.That(airlineInDb.ICAO, Is.EqualTo("NEW"));
        }
        
        [Test]
        public async Task UpdateAirline_ReturnsBadRequest_WhenIdsMismatch(){
            var updatedAirline = new Airline { Id = 2, IATA = "OU", ICAO = "CTN", Name = "Croatia" };
            var result = await _controller.UpdateAirline(10, updatedAirline);
            Assert.IsInstanceOf<BadRequestResult>(result);
        }
        
        [Test]
        public async Task UpdateAirline_ReturnsNotFound_WhenAirlineNotFound(){
            var updatedAirline = new Airline { Id = 100, IATA = "XX", ICAO = "XXX", Name = "Ghost Airline" };
            var result = await _controller.UpdateAirline(100, updatedAirline);
            Assert.IsInstanceOf<NotFoundResult>(result);
        }
        #endregion
        
        #region DeleteAirline(int id)
        
        [Test]
        public async Task DeleteAirline_RemovesAirline_WhenExists(){
            var airlineId=2;
            var result = await _controller.DeleteAirline(airlineId);
            Assert.IsInstanceOf<NoContentResult>(result);
            var deleted = await _context.Airlines.FindAsync(airlineId);
            Assert.IsNull(deleted);
        }
        
        [Test]
        public async Task DeleteAirline_ReturnsNotFound_WhenAirlineNotExist(){
            var airlineId=999;
            var result = await _controller.DeleteAirline(airlineId);
            Assert.IsInstanceOf<NotFoundObjectResult>(result);
            var notFound = result as NotFoundObjectResult;
            Assert.That(notFound, Is.Not.Null);
        }
        #endregion
    }
}