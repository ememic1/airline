using SIAirline.Models;

namespace SIAirline.Services.Interfaces
{
    public interface ILoyaltyService
    {
        Task<Loyalty> GetCustomerLoyaltyAsync(int customerId);
        Task AddPointsAsync(int customerId, double points, int? bookingId = null, string description = null);
        Task RemovePointsAsync(int customerId, double points, int? bookingId = null, string description = null);
        // Task IncrementBookingCountAsync(int customerId); // Racuna se sada automatski
        // Task DecrementBookingCountAsync(int customerId);//  pozivom metoda addPointsAsync ili removePointsAsync
        Task<LoyaltyClass> CalculateLoyaltyClassAsync(int customerId);
        Task UpdateLoyaltyClassAsync(int customerId);
        Task<bool> HasSufficientPointsAsync(int customerId, double requiredPoints);
        Task<CustomerDiscountInfo> GetCustomerDiscountInfoAsync(int customerId, int flightId);
    }
}