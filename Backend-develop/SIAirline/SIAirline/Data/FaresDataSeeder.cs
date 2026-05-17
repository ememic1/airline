using Microsoft.EntityFrameworkCore;
using SIAirline.Models;

namespace SIAirline.Data
{
    public static class FaresDataSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Fares>().HasData(
                new Fares
                {
                    Id = 1,
                    FareCode = "A123",
                    EconomyPrice = 150.00f,
                    BusinessPrice = 300.00f,
                    FirstClassPrice = 500.00f,
                    ValidFrom = new DateTime(2025, 11, 1),
                    ValidTo = new DateTime(2025, 11, 15)
                },
                new Fares
                {
                    Id = 2,
                    FareCode = "B123",
                    EconomyPrice = 180.00f,
                    BusinessPrice = 350.00f,
                    FirstClassPrice = 580.00f,
                    ValidFrom = new DateTime(2025, 11, 16),
                    ValidTo = new DateTime(2025, 11, 30)
                },
                new Fares
                {
                    Id = 3,
                    FareCode = "C123",
                    EconomyPrice = 200.00f,
                    BusinessPrice = 400.00f,
                    FirstClassPrice = 650.00f,
                    ValidFrom = new DateTime(2025, 12, 1),
                    ValidTo = new DateTime(2025, 12, 15)
                },
                new Fares
                {
                    Id = 4,
                    FareCode = "D123",
                    EconomyPrice = 250.00f,
                    BusinessPrice = 450.00f,
                    FirstClassPrice = 750.00f,
                    ValidFrom = new DateTime(2025, 12, 16),
                    ValidTo = new DateTime(2025, 12, 31)
                },
                new Fares
                {
                    Id = 5,
                    FareCode = "E123",
                    EconomyPrice = 300.00f,
                    BusinessPrice = 500.00f,
                    FirstClassPrice = 850.00f,
                    ValidFrom = new DateTime(2026, 1, 1),
                    ValidTo = new DateTime(2026, 1, 31)
                }
            );
        }
    }
}