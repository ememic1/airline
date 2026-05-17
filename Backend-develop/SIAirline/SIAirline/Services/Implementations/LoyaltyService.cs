using Microsoft.EntityFrameworkCore;
using SIAirline.Data;
using SIAirline.Models;
using SIAirline.Services.Interfaces;

namespace SIAirline.Services.Implementations
{
    public class LoyaltyService : ILoyaltyService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<LoyaltyService> _logger;

        // Tier thresholds (bookings in past year)
        private readonly Dictionary<LoyaltyClass, int> _tierBookingThresholds = new()
        {
            { LoyaltyClass.Bronze, 0 },
            { LoyaltyClass.Silver, 5 },
            { LoyaltyClass.Gold, 15 },
            { LoyaltyClass.Platinum, 30 },
            { LoyaltyClass.Diamond, 50 }
        };

        // Tier thresholds (points in past year)
        private readonly Dictionary<LoyaltyClass, double> _tierPointsThresholds = new()
        {
            { LoyaltyClass.Bronze, 0 },
            { LoyaltyClass.Silver, 2500 },
            { LoyaltyClass.Gold, 7500 },
            { LoyaltyClass.Platinum, 15000 },
            { LoyaltyClass.Diamond, 30000 }
        };

        // Grace period for tier retention (months)
        private readonly int _tierGracePeriodMonths = 3;

        public LoyaltyService(ApplicationDbContext context, ILogger<LoyaltyService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Loyalty> GetCustomerLoyaltyAsync(int customerId)
        {
            // var loyalty = await _context.Loyalty
            //     .Include(l => l.Customer)
            //     .Include(l => l.LoyaltyTransactions)
            //     .FirstOrDefaultAsync(l => l.Customer.Id == customerId);
            var customer = await _context.Customers
                .Include(c => c.Loyalty)
                .FirstOrDefaultAsync(c => c.Id == customerId) ?? throw new ArgumentException($"Customer with ID {customerId} not found.");

            var loyalty = customer.Loyalty;

            if (loyalty == null)
            {

                loyalty = new Loyalty
                {
                    Points = 0,
                    BookingCount = 0,
                    Class = LoyaltyClass.Bronze,
                    LastEvaluationDate = DateTime.UtcNow,
                    TierQualifiedDate = DateTime.UtcNow
                };

                _context.Loyalty.Add(loyalty);
                await _context.SaveChangesAsync();
            }

            return loyalty;
        }

        public async Task RecalculateCustomerLoyaltyAsync(int customerId)
        {
            var loyalty = await GetCustomerLoyaltyAsync(customerId);
            var oneYearAgo = DateTime.UtcNow.AddYears(-1);

            // Get all transactions from the past year
            var yearlyTransactions = await _context.LoyaltyTransactions
                .Where(lt => lt.CustomerId == customerId && lt.TransactionDate >= oneYearAgo)
                .ToListAsync();

            // Calculate points from past year
            loyalty.Points = yearlyTransactions.Sum(t => t.Points);

            // Calculate bookings from past year
            var yearlyBookings = await _context.Bookings
                .Where(b => b.CustomerId == customerId && 
                           b.BookingTime >= oneYearAgo && 
                           b.Status == BookingStatus.Confirmed)
                .CountAsync();

            loyalty.BookingCount = yearlyBookings;

            // Update tier based on current year activity
            await UpdateLoyaltyClassAsync(customerId);

            loyalty.LastEvaluationDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        public async Task AddPointsAsync(int customerId, double points, int? bookingId = null, string description = null)
        {
            if (points < 0)
                throw new ArgumentException("Points to add must be non-negative.");

            var loyalty = await GetCustomerLoyaltyAsync(customerId);

            // Create transaction record
            var transaction = new LoyaltyTransaction
            {
                CustomerId = customerId,
                Points = points,
                TransactionDate = DateTime.UtcNow,
                BookingId = bookingId,
                Description = description ?? $"Points earned from booking #{bookingId}"
            };

            _context.LoyaltyTransactions.Add(transaction);
            await _context.SaveChangesAsync();

            // Recalculate current year totals
            await RecalculateCustomerLoyaltyAsync(customerId);

            _logger.LogInformation($"Added {points} points to customer {customerId}. New total: {loyalty.Points}");
        }

        public async Task RemovePointsAsync(int customerId, double points, int? bookingId = null, string description = null)
        {
            if (points < 0)
                throw new ArgumentException("Points to remove must be non-negative.");

            var loyalty = await GetCustomerLoyaltyAsync(customerId);

            // Create negative transaction record
            var transaction = new LoyaltyTransaction
            {
                CustomerId = customerId,
                Points = -points, // Negative value
                TransactionDate = DateTime.UtcNow,
                BookingId = bookingId,
                Description = description ?? $"Points removed due to cancellation of booking #{bookingId}"
            };

            _context.LoyaltyTransactions.Add(transaction);
            await _context.SaveChangesAsync();

            // Recalculate current year totals
            await RecalculateCustomerLoyaltyAsync(customerId);

            _logger.LogInformation($"Removed {points} points from customer {customerId}. New total: {loyalty.Points}");
        }

        public async Task<LoyaltyClass> CalculateLoyaltyClassAsync(int customerId)
        {
            var loyalty = await GetCustomerLoyaltyAsync(customerId);
            
            // Check both booking count and points criteria for tier qualification
            var qualifyingBookings = loyalty.BookingCount;
            var qualifyingPoints = loyalty.Points;

            // Find the highest tier the customer qualifies for
            var qualifiedTier = LoyaltyClass.Bronze;

            foreach (var tier in Enum.GetValues<LoyaltyClass>().OrderByDescending(t => t))
            {
                var bookingThreshold = _tierBookingThresholds[tier];
                var pointsThreshold = _tierPointsThresholds[tier];

                // Customer must meet BOTH criteria (bookings AND points)
                if (qualifyingBookings >= bookingThreshold && qualifyingPoints >= pointsThreshold)
                {
                    qualifiedTier = tier;
                    break;
                }
            }

            return qualifiedTier;
        }

        public async Task UpdateLoyaltyClassAsync(int customerId)
        {
            var loyalty = await GetCustomerLoyaltyAsync(customerId);
            var newCalculatedClass = await CalculateLoyaltyClassAsync(customerId);
            var currentClass = loyalty.Class;

            // Handle tier upgrades
            if (newCalculatedClass > currentClass)
            {
                loyalty.Class = newCalculatedClass;
                loyalty.TierQualifiedDate = DateTime.UtcNow;
                loyalty.LastTierChangeDate = DateTime.UtcNow;
                
                _logger.LogInformation($"Customer {customerId} upgraded from {currentClass} to {newCalculatedClass}");
            }
            // Handle tier downgrades with grace period
            else if (newCalculatedClass < currentClass)
            {
                var graceEndDate = loyalty.TierQualifiedDate?.AddMonths(_tierGracePeriodMonths) ?? DateTime.UtcNow;
                
                // Only downgrade if grace period has expired
                if (DateTime.UtcNow > graceEndDate)
                {
                    loyalty.Class = newCalculatedClass;
                    loyalty.TierQualifiedDate = DateTime.UtcNow;
                    loyalty.LastTierChangeDate = DateTime.UtcNow;
                    
                    _logger.LogInformation($"Customer {customerId} downgraded from {currentClass} to {newCalculatedClass} after grace period");
                }
                else
                {
                    _logger.LogInformation($"Customer {customerId} qualifies for {newCalculatedClass} but retained {currentClass} due to grace period (expires: {graceEndDate})");
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task<CustomerDiscountInfo> GetCustomerDiscountInfoAsync(int customerId, int flightId)
        {
            await RecalculateCustomerLoyaltyAsync(customerId);
            var loyalty = await GetCustomerLoyaltyAsync(customerId);
            
            var flight = await _context.Flights
                .Include(f => f.Fares)
                .FirstOrDefaultAsync(f => f.Id == flightId) ?? 
                throw new ArgumentException($"Flight with ID {flightId} not found.");

            var fares = flight.Fares ?? 
                throw new ArgumentException($"Fares for flight with ID {flightId} not found.");
            
            var loyaltyClass = loyalty.Class;

            // Get the discount percentage based on loyalty class
            var discountPercentage = loyaltyClass switch
            {
                LoyaltyClass.Bronze => fares.BronzeTierDiscount,
                LoyaltyClass.Silver => fares.SilverTierDiscount,
                LoyaltyClass.Gold => fares.GoldTierDiscount,
                LoyaltyClass.Platinum => fares.PlatinumTierDiscount,
                LoyaltyClass.Diamond => fares.DiamondTierDiscount,
                _ => 0f
            };

            // Calculate discounted prices for each class
            var economyDiscountedPrice = fares.EconomyPrice * (1 - discountPercentage);
            var businessDiscountedPrice = fares.BusinessPrice * (1 - discountPercentage);
            var firstClassDiscountedPrice = fares.FirstClassPrice * (1 - discountPercentage);

            return new CustomerDiscountInfo
            {
                CustomerId = customerId,
                FlightId = flightId,
                LoyaltyClass = loyaltyClass.ToString(),
                DiscountPercentage = discountPercentage,
                BookingCount = loyalty.BookingCount,
                Points = loyalty.Points,
                TierQualifiedDate = loyalty.TierQualifiedDate,
                GracePeriodEnd = loyalty.TierQualifiedDate?.AddMonths(_tierGracePeriodMonths),
                OriginalPrices = new PriceInfo
                {
                    EconomyPrice = fares.EconomyPrice,
                    BusinessPrice = fares.BusinessPrice,
                    FirstClassPrice = fares.FirstClassPrice
                },
                DiscountedPrices = new PriceInfo
                {
                    EconomyPrice = economyDiscountedPrice,
                    BusinessPrice = businessDiscountedPrice,
                    FirstClassPrice = firstClassDiscountedPrice
                },
                Savings = new PriceInfo
                {
                    EconomyPrice = fares.EconomyPrice - economyDiscountedPrice,
                    BusinessPrice = fares.BusinessPrice - businessDiscountedPrice,
                    FirstClassPrice = fares.FirstClassPrice - firstClassDiscountedPrice
                }
            };
        }

        public async Task<bool> HasSufficientPointsAsync(int customerId, double requiredPoints)
        {
            var loyalty = await GetCustomerLoyaltyAsync(customerId);
            return loyalty.Points >= requiredPoints;
        }

        // Method to clean up old transactions (run periodically)
        public async Task CleanupExpiredTransactionsAsync()
        {
            var cutoffDate = DateTime.UtcNow.AddYears(-2); // Keep 2 years of history

            var expiredTransactions = await _context.LoyaltyTransactions
                .Where(lt => lt.TransactionDate < cutoffDate)
                .ToListAsync();

            if (expiredTransactions.Any())
            {
                _context.LoyaltyTransactions.RemoveRange(expiredTransactions);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation($"Cleaned up {expiredTransactions.Count} expired loyalty transactions");
            }
        }

        // Method to process tier evaluations for all customers (run monthly)
        public async Task ProcessAllCustomerTierEvaluationsAsync()
        {
            var customers = await _context.Customers
                .Where(c => c.Loyalty != null)
                .Select(c => c.Id)
                .ToListAsync();

            foreach (var customerId in customers)
            {
                try
                {
                    await RecalculateCustomerLoyaltyAsync(customerId);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error processing tier evaluation for customer {customerId}: {ex.Message}");
                }
            }

            _logger.LogInformation($"Processed tier evaluations for {customers.Count} customers");
        }
    }
}