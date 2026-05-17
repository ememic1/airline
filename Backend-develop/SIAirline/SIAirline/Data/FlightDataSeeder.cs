using System;
using Microsoft.EntityFrameworkCore;
using SIAirline.Models;

namespace SIAirline.Data
{
    public static class FlightDataSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Flight>().HasData(
                new Flight
                {
                    Id = 1,
                    FlightNumber = "SI101",
                    AircraftId = 20, 
                    DepartureDestinationId = 69, 
                    ArrivalDestinationId = 102, 
                    DepartureTime = new DateTime(2025, 11, 1, 8, 0, 0), 
                    ArrivalTime = new DateTime(2025, 11, 1, 10, 45, 0),
                    Status = FlightStatus.Scheduled,
                    Schedule = "1234567", // Every day of the week
                    ValidFrom = new DateTime(2025, 11, 1),
                    ValidTo = new DateTime(2025, 11, 15),
                    FaresId = 1, // Using FaresId instead of direct price fields
                    Capacity = 328,
                    AvailableSeats = 328
                },

                new Flight
                {
                    Id = 2,
                    FlightNumber = "SI101",
                    AircraftId = 20, 
                    DepartureDestinationId = 69, 
                    ArrivalDestinationId = 102, 
                    DepartureTime = new DateTime(2025, 11, 2, 8, 0, 0), 
                    ArrivalTime = new DateTime(2025, 11, 2, 10, 45, 0),
                    Status = FlightStatus.Scheduled,
                    Schedule = "1234567", // Every day of the week
                    ValidFrom = new DateTime(2025, 11, 1),
                    ValidTo = new DateTime(2025, 11, 15),
                    FaresId = 1, // Using FaresId instead of direct price fields
                    Capacity = 328,
                    AvailableSeats = 328
                },
                
                new Flight
                {
                    Id = 3,
                    FlightNumber = "SI101",
                    AircraftId = 20, 
                    DepartureDestinationId = 69, 
                    ArrivalDestinationId = 102, 
                    DepartureTime = new DateTime(2025, 11, 3, 8, 0, 0), 
                    ArrivalTime = new DateTime(2025, 11, 3, 10, 45, 0),
                    Status = FlightStatus.Scheduled,
                    Schedule = "1234567", // Every day of the week
                    ValidFrom = new DateTime(2025, 11, 1),
                    ValidTo = new DateTime(2025, 11, 15),
                    FaresId = 1, // Using FaresId instead of direct price fields
                    Capacity = 328,
                    AvailableSeats = 328
                },

                new Flight
                {
                    Id = 4,
                    FlightNumber = "SI101",
                    AircraftId = 20, 
                    DepartureDestinationId = 69, 
                    ArrivalDestinationId = 102, 
                    DepartureTime = new DateTime(2025, 11, 4, 8, 0, 0), 
                    ArrivalTime = new DateTime(2025, 11, 4, 10, 45, 0),
                    Status = FlightStatus.Scheduled,
                    Schedule = "1234567", // Every day of the week
                    ValidFrom = new DateTime(2025, 11, 1),
                    ValidTo = new DateTime(2025, 11, 15),
                    FaresId = 1, // Using FaresId instead of direct price fields
                    Capacity = 328,
                    AvailableSeats = 328
                },

                new Flight
                {
                    Id = 5,
                    FlightNumber = "SI101",
                    AircraftId = 20, 
                    DepartureDestinationId = 69, 
                    ArrivalDestinationId = 102, 
                    DepartureTime = new DateTime(2025, 11, 5, 8, 0, 0), 
                    ArrivalTime = new DateTime(2025, 11, 5, 10, 45, 0),
                    Status = FlightStatus.Scheduled,
                    Schedule = "1234567", // Every day of the week
                    ValidFrom = new DateTime(2025, 11, 1),
                    ValidTo = new DateTime(2025, 11, 15),
                    FaresId = 1, // Using FaresId instead of direct price fields
                    Capacity = 328,
                    AvailableSeats = 328
                },

                new Flight
                {
                    Id = 6,
                    FlightNumber = "SI101",
                    AircraftId = 20, 
                    DepartureDestinationId = 69, 
                    ArrivalDestinationId = 102, 
                    DepartureTime = new DateTime(2025, 11, 6, 8, 0, 0), 
                    ArrivalTime = new DateTime(2025, 11, 6, 10, 45, 0),
                    Status = FlightStatus.Scheduled,
                    Schedule = "1234567", // Every day of the week
                    ValidFrom = new DateTime(2025, 11, 1),
                    ValidTo = new DateTime(2025, 11, 15),
                    FaresId = 1, // Using FaresId instead of direct price fields
                    Capacity = 328,
                    AvailableSeats = 328
                },

                new Flight
                {
                    Id = 7,
                    FlightNumber = "SI101",
                    AircraftId = 20, 
                    DepartureDestinationId = 69, 
                    ArrivalDestinationId = 102, 
                    DepartureTime = new DateTime(2025, 11, 7, 8, 0, 0), 
                    ArrivalTime = new DateTime(2025, 11, 7, 10, 45, 0),
                    Status = FlightStatus.Scheduled,
                    Schedule = "1234567", // Every day of the week
                    ValidFrom = new DateTime(2025, 11, 1),
                    ValidTo = new DateTime(2025, 11, 15),
                    FaresId = 1, // Using FaresId instead of direct price fields
                    Capacity = 328,
                    AvailableSeats = 328
                },

                new Flight
                {
                    Id = 8,
                    FlightNumber = "SI101",
                    AircraftId = 20, 
                    DepartureDestinationId = 69, 
                    ArrivalDestinationId = 102, 
                    DepartureTime = new DateTime(2025, 11, 8, 8, 0, 0), 
                    ArrivalTime = new DateTime(2025, 11, 8, 10, 45, 0),
                    Status = FlightStatus.Scheduled,
                    Schedule = "1234567", // Every day of the week
                    ValidFrom = new DateTime(2025, 11, 1),
                    ValidTo = new DateTime(2025, 11, 15),
                    FaresId = 1, // Using FaresId instead of direct price fields
                    Capacity = 328,
                    AvailableSeats = 328
                },

                new Flight
                {
                    Id = 9,
                    FlightNumber = "SI101",
                    AircraftId = 20, 
                    DepartureDestinationId = 69, 
                    ArrivalDestinationId = 102, 
                    DepartureTime = new DateTime(2025, 11, 9, 8, 0, 0), 
                    ArrivalTime = new DateTime(2025, 11, 9, 10, 45, 0),
                    Status = FlightStatus.Scheduled,
                    Schedule = "1234567", // Every day of the week
                    ValidFrom = new DateTime(2025, 11, 1),
                    ValidTo = new DateTime(2025, 11, 15),
                    FaresId = 1, // Using FaresId instead of direct price fields
                    Capacity = 328,
                    AvailableSeats = 328
                },

                new Flight
                {
                    Id = 10,
                    FlightNumber = "SI101",
                    AircraftId = 20, 
                    DepartureDestinationId = 69, 
                    ArrivalDestinationId = 102, 
                    DepartureTime = new DateTime(2025, 11, 10, 8, 0, 0), 
                    ArrivalTime = new DateTime(2025, 11, 10, 10, 45, 0),
                    Status = FlightStatus.Scheduled,
                    Schedule = "1234567", // Every day of the week
                    ValidFrom = new DateTime(2025, 11, 1),
                    ValidTo = new DateTime(2025, 11, 15),
                    FaresId = null, // Using FaresId instead of direct price fields
                    Capacity = 328,
                    AvailableSeats = 328
                },

                new Flight
                {
                    Id = 11,
                    FlightNumber = "SI101",
                    AircraftId = 20, 
                    DepartureDestinationId = 69, 
                    ArrivalDestinationId = 102, 
                    DepartureTime = new DateTime(2025, 11, 11, 8, 0, 0), 
                    ArrivalTime = new DateTime(2025, 11, 11, 10, 45, 0),
                    Status = FlightStatus.Scheduled,
                    Schedule = "1234567", // Every day of the week
                    ValidFrom = new DateTime(2025, 11, 1),
                    ValidTo = new DateTime(2025, 11, 15),
                    FaresId = null, // Using FaresId instead of direct price fields
                    Capacity = 328,
                    AvailableSeats = 328
                },

                new Flight
                {
                    Id = 12,
                    FlightNumber = "SI101",
                    AircraftId = 20, 
                    DepartureDestinationId = 69, 
                    ArrivalDestinationId = 102, 
                    DepartureTime = new DateTime(2025, 11, 12, 8, 0, 0), 
                    ArrivalTime = new DateTime(2025, 11, 12, 10, 45, 0),
                    Status = FlightStatus.Scheduled,
                    Schedule = "1234567", // Every day of the week
                    ValidFrom = new DateTime(2025, 11, 1),
                    ValidTo = new DateTime(2025, 11, 15),
                    FaresId = null, // Using FaresId instead of direct price fields
                    Capacity = 328,
                    AvailableSeats = 328
                },

                new Flight
                {
                    Id = 13,
                    FlightNumber = "SI101",
                    AircraftId = 20, 
                    DepartureDestinationId = 69, 
                    ArrivalDestinationId = 102, 
                    DepartureTime = new DateTime(2025, 11, 13, 8, 0, 0), 
                    ArrivalTime = new DateTime(2025, 11, 13, 10, 45, 0),
                    Status = FlightStatus.Scheduled,
                    Schedule = "1234567", // Every day of the week
                    ValidFrom = new DateTime(2025, 11, 1),
                    ValidTo = new DateTime(2025, 11, 15),
                    FaresId = null, // Using FaresId instead of direct price fields
                    Capacity = 328,
                    AvailableSeats = 328
                },

                new Flight
                {
                    Id = 14,
                    FlightNumber = "SI101",
                    AircraftId = 20, 
                    DepartureDestinationId = 69, 
                    ArrivalDestinationId = 102, 
                    DepartureTime = new DateTime(2025, 11, 14, 8, 0, 0), 
                    ArrivalTime = new DateTime(2025, 11, 14, 10, 45, 0),
                    Status = FlightStatus.Scheduled,
                    Schedule = "1234567", // Every day of the week
                    ValidFrom = new DateTime(2025, 11, 1),
                    ValidTo = new DateTime(2025, 11, 15),
                    FaresId = null, // Using FaresId instead of direct price fields
                    Capacity = 328,
                    AvailableSeats = 328
                },

                new Flight
                {
                    Id = 15,
                    FlightNumber = "SI101",
                    AircraftId = 20, 
                    DepartureDestinationId = 69, 
                    ArrivalDestinationId = 102, 
                    DepartureTime = new DateTime(2025, 11, 15, 8, 0, 0), 
                    ArrivalTime = new DateTime(2025, 11, 15, 10, 45, 0),
                    Status = FlightStatus.Scheduled,
                    Schedule = "1234567", // Every day of the week
                    ValidFrom = new DateTime(2025, 11, 1),
                    ValidTo = new DateTime(2025, 11, 15),
                    FaresId = null, // Using FaresId instead of direct price fields
                    Capacity = 328,
                    AvailableSeats = 328
                }
            );
        }
    }
}

