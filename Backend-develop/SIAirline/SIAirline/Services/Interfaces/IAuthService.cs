using SIAirline.Models;

namespace SIAirline.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(LoginRequest request);
        string GeneratePasswordHash(string password);
        bool VerifyPassword(string password, string passwordHash);
        string GenerateTokenForCustomer(Customer customer);
        Task<Customer> GetCustomerByUsernameAsync(string username);
        Task<Customer> GetCustomerByEmailAsync(string email);
        Task<bool> RegisterCustomerAsync(Customer customer);
        Task<User> GetUserByUsernameAsync(string username);
        string GenerateTokenForUser(User user);

    }
}
