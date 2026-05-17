// Updated CustomerDiscountInfo.cs
namespace SIAirline.Models
{
    public class CustomerDiscountInfo
    {
        public int CustomerId { get; set; }
        public int FlightId { get; set; }
        public string LoyaltyClass { get; set; }
        public float DiscountPercentage { get; set; }
        public int BookingCount { get; set; }
        public double Points { get; set; }
        public DateTime? TierQualifiedDate { get; set; }
        public DateTime? GracePeriodEnd { get; set; }
        public PriceInfo OriginalPrices { get; set; }
        public PriceInfo DiscountedPrices { get; set; }
        public PriceInfo Savings { get; set; }
    }

    public class PriceInfo
    {
        public double EconomyPrice { get; set; }
        public double BusinessPrice { get; set; }
        public double FirstClassPrice { get; set; }
    }
}
