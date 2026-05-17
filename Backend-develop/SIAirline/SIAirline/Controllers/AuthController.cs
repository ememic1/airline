using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIAirline.Models;
using SIAirline.Services.Interfaces;
using System.Security.Claims;

namespace SIAirline.Controllers
{
    public class RegisterRequest
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Password { get; set; }
        public string Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var existingCustomerByUsername = await _authService.GetCustomerByUsernameAsync(request.Username);
            if (existingCustomerByUsername != null)
                return BadRequest(new { message = "Username is already taken." });

            var existingCustomerByEmail = await _authService.GetCustomerByEmailAsync(request.Email);
            if (existingCustomerByEmail != null)
                return BadRequest(new { message = "Email is already registered." });

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);
            Gender parsedGender = 0;
            if (request.Gender.ToLower() == "male") parsedGender = Gender.Male;
            else parsedGender = Gender.Female;

            var newCustomer = new Customer
            {
                Username = request.Username,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                PasswordHash = hashedPassword,
                Gender = parsedGender,
                DateOfBirth = request.DateOfBirth,
                ResetToken = " ",
                VerificationToken = Guid.NewGuid().ToString()
            };

            var result = await _authService.RegisterCustomerAsync(newCustomer);

            if (!result)
                return StatusCode(500, new { message = "Failed to register customer." });

            return Ok(new { message = "Customer registered successfully." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var response = await _authService.LoginAsync(request);

            if (response == null)
                return Unauthorized(new { message = "Invalid username or password" });

            return Ok(response);
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult GetCurrentCustomer()
        {
            var customerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var username = User.FindFirst(ClaimTypes.Name)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            return Ok(new
            {
                Id = customerId,
                Username = username,
                Email = email,
                Role = role
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin-only")]
        public IActionResult AdminOnly()
        {
            return Ok(new { message = "You have admin access" });
        }
    }
}
