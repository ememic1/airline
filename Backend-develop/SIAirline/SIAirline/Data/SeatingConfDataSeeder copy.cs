using Microsoft.EntityFrameworkCore;
using SIAirline.Models;

namespace SIAirline.Data
{
    public static class SeatingConfDataSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<SeatingConfig>().HasData(
                // AircraftId = 1, Model = "F100", Description = "Fokker 100"
                new SeatingConfig { Id = 1, AircraftId = 1, SeatClass = SeatClass.Economy, RowCount = 18, SeatsPerRow = 5 }, // ~90 seats (2-3)
                new SeatingConfig { Id = 2, AircraftId = 1, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (2-2)
                new SeatingConfig { Id = 3, AircraftId = 1, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 2, Model = "B461", Description = "BAe 146-100 Pax"
                new SeatingConfig { Id = 4, AircraftId = 2, SeatClass = SeatClass.Economy, RowCount = 14, SeatsPerRow = 5 }, // ~70 seats (2-3)
                new SeatingConfig { Id = 5, AircraftId = 2, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Often All-Economy)
                new SeatingConfig { Id = 6, AircraftId = 2, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 3, Model = "B462", Description = "BAe 146-200 Pax"
                new SeatingConfig { Id = 7, AircraftId = 3, SeatClass = SeatClass.Economy, RowCount = 18, SeatsPerRow = 5 }, // ~90 seats (2-3)
                new SeatingConfig { Id = 8, AircraftId = 3, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (2-2)
                new SeatingConfig { Id = 9, AircraftId = 3, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 4, Model = "B463", Description = "BAe 146-300 Pax"
                new SeatingConfig { Id = 10, AircraftId = 4, SeatClass = SeatClass.Economy, RowCount = 20, SeatsPerRow = 5 }, // ~100 seats (2-3)
                new SeatingConfig { Id = 11, AircraftId = 4, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (2-2)
                new SeatingConfig { Id = 12, AircraftId = 4, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 5, Model = "E290", Description = "Embraer E190-E2"
                new SeatingConfig { Id = 13, AircraftId = 5, SeatClass = SeatClass.Economy, RowCount = 24, SeatsPerRow = 4 }, // ~96 seats (2-2)
                new SeatingConfig { Id = 14, AircraftId = 5, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (2-2, more pitch)
                new SeatingConfig { Id = 15, AircraftId = 5, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 6, Model = "E295", Description = "Embraer E195-E2"
                new SeatingConfig { Id = 16, AircraftId = 6, SeatClass = SeatClass.Economy, RowCount = 30, SeatsPerRow = 4 }, // ~120 seats (2-2)
                new SeatingConfig { Id = 17, AircraftId = 6, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (2-2, more pitch)
                new SeatingConfig { Id = 18, AircraftId = 6, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 7, Model = "BCS1", Description = "Airbus A220-100"
                new SeatingConfig { Id = 19, AircraftId = 7, SeatClass = SeatClass.Economy, RowCount = 20, SeatsPerRow = 5 }, // ~100 seats (2-3)
                new SeatingConfig { Id = 20, AircraftId = 7, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (2-2)
                new SeatingConfig { Id = 21, AircraftId = 7, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 8, Model = "BCS3", Description = "Airbus A220-300"
                new SeatingConfig { Id = 22, AircraftId = 8, SeatClass = SeatClass.Economy, RowCount = 26, SeatsPerRow = 5 }, // ~130 seats (2-3)
                new SeatingConfig { Id = 23, AircraftId = 8, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (2-2)
                new SeatingConfig { Id = 24, AircraftId = 8, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 9, Model = "A310", Description = "Airbus A310 all pax models"
                new SeatingConfig { Id = 25, AircraftId = 9, SeatClass = SeatClass.Economy, RowCount = 28, SeatsPerRow = 8 }, // ~224 seats (2-4-2)
                new SeatingConfig { Id = 26, AircraftId = 9, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 6 }, // ~24 seats (2-2-2)
                new SeatingConfig { Id = 27, AircraftId = 9, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Rarely configured with First)

                // AircraftId = 10, Model = "A318", Description = "Airbus A318"
                new SeatingConfig { Id = 28, AircraftId = 10, SeatClass = SeatClass.Economy, RowCount = 16, SeatsPerRow = 6 }, // ~96 seats (3-3)
                new SeatingConfig { Id = 29, AircraftId = 10, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (2-2)
                new SeatingConfig { Id = 30, AircraftId = 10, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A, except unique all-biz config)

                // AircraftId = 11, Model = "A319", Description = "Airbus A319 Ceo"
                new SeatingConfig { Id = 31, AircraftId = 11, SeatClass = SeatClass.Economy, RowCount = 21, SeatsPerRow = 6 }, // ~126 seats (3-3)
                new SeatingConfig { Id = 32, AircraftId = 11, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (2-2)
                new SeatingConfig { Id = 33, AircraftId = 11, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 12, Model = "A19N", Description = "Airbus A319 Neo"
                new SeatingConfig { Id = 34, AircraftId = 12, SeatClass = SeatClass.Economy, RowCount = 22, SeatsPerRow = 6 }, // ~132 seats (3-3)
                new SeatingConfig { Id = 35, AircraftId = 12, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (2-2)
                new SeatingConfig { Id = 36, AircraftId = 12, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 13, Model = "A320", Description = "Airbus A320-100/200 Ceo"
                new SeatingConfig { Id = 37, AircraftId = 13, SeatClass = SeatClass.Economy, RowCount = 25, SeatsPerRow = 6 }, // ~150 seats (3-3)
                new SeatingConfig { Id = 38, AircraftId = 13, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (2-2)
                new SeatingConfig { Id = 39, AircraftId = 13, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 14, Model = "A321", Description = "Airbus A321-100/200 Ceo"
                new SeatingConfig { Id = 40, AircraftId = 14, SeatClass = SeatClass.Economy, RowCount = 31, SeatsPerRow = 6 }, // ~186 seats (3-3)
                new SeatingConfig { Id = 41, AircraftId = 14, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (2-2)
                new SeatingConfig { Id = 42, AircraftId = 14, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A, some exceptions)

                // AircraftId = 15, Model = "A21N", Description = "Airbus A321-200 Neo"
                new SeatingConfig { Id = 43, AircraftId = 15, SeatClass = SeatClass.Economy, RowCount = 33, SeatsPerRow = 6 }, // ~198 seats (3-3)
                new SeatingConfig { Id = 44, AircraftId = 15, SeatClass = SeatClass.Business, RowCount = 5, SeatsPerRow = 4 }, // ~20 seats (2-2)
                new SeatingConfig { Id = 45, AircraftId = 15, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 16, Model = "A332", Description = "Airbus A330-200"
                new SeatingConfig { Id = 46, AircraftId = 16, SeatClass = SeatClass.Economy, RowCount = 30, SeatsPerRow = 8 }, // ~240 seats (2-4-2)
                new SeatingConfig { Id = 47, AircraftId = 16, SeatClass = SeatClass.Business, RowCount = 6, SeatsPerRow = 4 }, // ~24 seats (1-2-1 or 2-2-2)
                new SeatingConfig { Id = 48, AircraftId = 16, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Less common than Biz)

                // AircraftId = 17, Model = "A333", Description = "Airbus A330-300"
                new SeatingConfig { Id = 49, AircraftId = 17, SeatClass = SeatClass.Economy, RowCount = 36, SeatsPerRow = 8 }, // ~288 seats (2-4-2)
                new SeatingConfig { Id = 50, AircraftId = 17, SeatClass = SeatClass.Business, RowCount = 7, SeatsPerRow = 4 }, // ~28 seats (1-2-1 or 2-2-2)
                new SeatingConfig { Id = 51, AircraftId = 17, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Less common than Biz)

                // AircraftId = 18, Model = "A340", Description = "Airbus A340 all models" (Using A340-300 as base)
                new SeatingConfig { Id = 52, AircraftId = 18, SeatClass = SeatClass.Economy, RowCount = 35, SeatsPerRow = 8 }, // ~280 seats (2-4-2)
                new SeatingConfig { Id = 53, AircraftId = 18, SeatClass = SeatClass.Business, RowCount = 6, SeatsPerRow = 6 }, // ~36 seats (2-2-2)
                new SeatingConfig { Id = 54, AircraftId = 18, SeatClass = SeatClass.First, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (1-2-1)

                // AircraftId = 19, Model = "A342", Description = "Airbus A340-200"
                new SeatingConfig { Id = 55, AircraftId = 19, SeatClass = SeatClass.Economy, RowCount = 30, SeatsPerRow = 8 }, // ~240 seats (2-4-2)
                new SeatingConfig { Id = 56, AircraftId = 19, SeatClass = SeatClass.Business, RowCount = 6, SeatsPerRow = 6 }, // ~36 seats (2-2-2)
                new SeatingConfig { Id = 57, AircraftId = 19, SeatClass = SeatClass.First, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (1-2-1)

                // AircraftId = 20, Model = "A343", Description = "Airbus A340-300"
                new SeatingConfig { Id = 58, AircraftId = 20, SeatClass = SeatClass.Economy, RowCount = 35, SeatsPerRow = 8 }, // ~280 seats (2-4-2)
                new SeatingConfig { Id = 59, AircraftId = 20, SeatClass = SeatClass.Business, RowCount = 6, SeatsPerRow = 6 }, // ~36 seats (2-2-2)
                new SeatingConfig { Id = 60, AircraftId = 20, SeatClass = SeatClass.First, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (1-2-1)

                // AircraftId = 21, Model = "A345", Description = "Airbus A340-500"
                new SeatingConfig { Id = 61, AircraftId = 21, SeatClass = SeatClass.Economy, RowCount = 38, SeatsPerRow = 8 }, // ~304 seats (2-4-2)
                new SeatingConfig { Id = 62, AircraftId = 21, SeatClass = SeatClass.Business, RowCount = 8, SeatsPerRow = 6 }, // ~48 seats (2-2-2 or 1-2-1)
                new SeatingConfig { Id = 63, AircraftId = 21, SeatClass = SeatClass.First, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (1-2-1)

                // AircraftId = 22, Model = "A346", Description = "Airbus A340-600"
                new SeatingConfig { Id = 64, AircraftId = 22, SeatClass = SeatClass.Economy, RowCount = 42, SeatsPerRow = 8 }, // ~336 seats (2-4-2)
                new SeatingConfig { Id = 65, AircraftId = 22, SeatClass = SeatClass.Business, RowCount = 10, SeatsPerRow = 6 }, // ~60 seats (2-2-2 or 1-2-1)
                new SeatingConfig { Id = 66, AircraftId = 22, SeatClass = SeatClass.First, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (1-2-1)

                // AircraftId = 23, Model = "A35K", Description = "Airbus A350-1000"
                new SeatingConfig { Id = 67, AircraftId = 23, SeatClass = SeatClass.Economy, RowCount = 34, SeatsPerRow = 9 }, // ~306 seats (3-3-3)
                new SeatingConfig { Id = 68, AircraftId = 23, SeatClass = SeatClass.Business, RowCount = 12, SeatsPerRow = 4 }, // ~48 seats (1-2-1)
                new SeatingConfig { Id = 69, AircraftId = 23, SeatClass = SeatClass.First, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (1-2-1, less common)

                // AircraftId = 24, Model = "A388", Description = "Airbus A380 pax"
                new SeatingConfig { Id = 70, AircraftId = 24, SeatClass = SeatClass.Economy, RowCount = 40, SeatsPerRow = 10 }, // ~400 seats (3-4-3 Main Deck)
                new SeatingConfig { Id = 71, AircraftId = 24, SeatClass = SeatClass.Business, RowCount = 19, SeatsPerRow = 4 }, // ~76 seats (1-2-1 Upper Deck common)
                new SeatingConfig { Id = 72, AircraftId = 24, SeatClass = SeatClass.First, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (1-2-1 Main or Upper Deck)

                // AircraftId = 25, Model = "B703", Description = "Boeing 707-300 pax"
                new SeatingConfig { Id = 73, AircraftId = 25, SeatClass = SeatClass.Economy, RowCount = 25, SeatsPerRow = 6 }, // ~150 seats (3-3)
                new SeatingConfig { Id = 74, AircraftId = 25, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (2-2)
                new SeatingConfig { Id = 75, AircraftId = 25, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (often 2-class)

                // AircraftId = 26, Model = "B712", Description = "Boeing 717"
                new SeatingConfig { Id = 76, AircraftId = 26, SeatClass = SeatClass.Economy, RowCount = 18, SeatsPerRow = 5 }, // ~90 seats (2-3)
                new SeatingConfig { Id = 77, AircraftId = 26, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (2-2)
                new SeatingConfig { Id = 78, AircraftId = 26, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 27, Model = "B721", Description = "Boeing 727-100 pax"
                new SeatingConfig { Id = 79, AircraftId = 27, SeatClass = SeatClass.Economy, RowCount = 17, SeatsPerRow = 6 }, // ~102 seats (3-3)
                new SeatingConfig { Id = 80, AircraftId = 27, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (2-2)
                new SeatingConfig { Id = 81, AircraftId = 27, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Often 2-class)

                // AircraftId = 28, Model = "B722", Description = "Boeing 727-200 pax"
                new SeatingConfig { Id = 82, AircraftId = 28, SeatClass = SeatClass.Economy, RowCount = 24, SeatsPerRow = 6 }, // ~144 seats (3-3)
                new SeatingConfig { Id = 83, AircraftId = 28, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (2-2)
                new SeatingConfig { Id = 84, AircraftId = 28, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Often 2-class)

                // AircraftId = 29, Model = "B731", Description = "Boeing 737-100 pax"
                new SeatingConfig { Id = 85, AircraftId = 29, SeatClass = SeatClass.Economy, RowCount = 15, SeatsPerRow = 6 }, // ~90 seats (3-3)
                new SeatingConfig { Id = 86, AircraftId = 29, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Primarily All-Economy)
                new SeatingConfig { Id = 87, AircraftId = 29, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 30, Model = "B732", Description = "Boeing 737-200 pax"
                new SeatingConfig { Id = 88, AircraftId = 30, SeatClass = SeatClass.Economy, RowCount = 18, SeatsPerRow = 6 }, // ~108 seats (3-3)
                new SeatingConfig { Id = 89, AircraftId = 30, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (2-2)
                new SeatingConfig { Id = 90, AircraftId = 30, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 31, Model = "B733", Description = "Boeing 737-300 pax"
                new SeatingConfig { Id = 91, AircraftId = 31, SeatClass = SeatClass.Economy, RowCount = 21, SeatsPerRow = 6 }, // ~126 seats (3-3)
                new SeatingConfig { Id = 92, AircraftId = 31, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (2-2)
                new SeatingConfig { Id = 93, AircraftId = 31, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 32, Model = "B734", Description = "Boeing 737-400 pax"
                new SeatingConfig { Id = 94, AircraftId = 32, SeatClass = SeatClass.Economy, RowCount = 24, SeatsPerRow = 6 }, // ~144 seats (3-3)
                new SeatingConfig { Id = 95, AircraftId = 32, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (2-2)
                new SeatingConfig { Id = 96, AircraftId = 32, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 33, Model = "B735", Description = "Boeing 737-500 pax"
                new SeatingConfig { Id = 97, AircraftId = 33, SeatClass = SeatClass.Economy, RowCount = 18, SeatsPerRow = 6 }, // ~108 seats (3-3)
                new SeatingConfig { Id = 98, AircraftId = 33, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (2-2)
                new SeatingConfig { Id = 99, AircraftId = 33, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 34, Model = "B736", Description = "Boeing 737-600 pax"
                new SeatingConfig { Id = 100, AircraftId = 34, SeatClass = SeatClass.Economy, RowCount = 18, SeatsPerRow = 6 }, // ~108 seats (3-3)
                new SeatingConfig { Id = 101, AircraftId = 34, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (2-2)
                new SeatingConfig { Id = 102, AircraftId = 34, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 35, Model = "B738", Description = "Boeing 737-800 pax"
                new SeatingConfig { Id = 103, AircraftId = 35, SeatClass = SeatClass.Economy, RowCount = 27, SeatsPerRow = 6 }, // ~162 seats (3-3)
                new SeatingConfig { Id = 104, AircraftId = 35, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (2-2)
                new SeatingConfig { Id = 105, AircraftId = 35, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 36, Model = "B739", Description = "Boeing 737-900 pax"
                new SeatingConfig { Id = 106, AircraftId = 36, SeatClass = SeatClass.Economy, RowCount = 29, SeatsPerRow = 6 }, // ~174 seats (3-3)
                new SeatingConfig { Id = 107, AircraftId = 36, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (2-2)
                new SeatingConfig { Id = 108, AircraftId = 36, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 37, Model = "B737", Description = "Boeing 737-700 pax"
                new SeatingConfig { Id = 109, AircraftId = 37, SeatClass = SeatClass.Economy, RowCount = 21, SeatsPerRow = 6 }, // ~126 seats (3-3)
                new SeatingConfig { Id = 110, AircraftId = 37, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (2-2)
                new SeatingConfig { Id = 111, AircraftId = 37, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 38, Model = "B741", Description = "Boeing 747-100 pax"
                new SeatingConfig { Id = 112, AircraftId = 38, SeatClass = SeatClass.Economy, RowCount = 45, SeatsPerRow = 10 }, // ~450 seats (3-4-3)
                new SeatingConfig { Id = 113, AircraftId = 38, SeatClass = SeatClass.Business, RowCount = 8, SeatsPerRow = 6 }, // ~48 seats (2-2-2 Upper Deck or 2-3-2 Main)
                new SeatingConfig { Id = 114, AircraftId = 38, SeatClass = SeatClass.First, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (1-2-1 or 2-2 Nose)

                // AircraftId = 39, Model = "B742", Description = "Boeing 747-200 pax"
                new SeatingConfig { Id = 115, AircraftId = 39, SeatClass = SeatClass.Economy, RowCount = 46, SeatsPerRow = 10 }, // ~460 seats (3-4-3)
                new SeatingConfig { Id = 116, AircraftId = 39, SeatClass = SeatClass.Business, RowCount = 8, SeatsPerRow = 6 }, // ~48 seats (2-2-2 Upper Deck or 2-3-2 Main)
                new SeatingConfig { Id = 117, AircraftId = 39, SeatClass = SeatClass.First, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (1-2-1 or 2-2 Nose)

                // AircraftId = 40, Model = "B743", Description = "Boeing 747-300 pax" (Stretched Upper Deck)
                new SeatingConfig { Id = 118, AircraftId = 40, SeatClass = SeatClass.Economy, RowCount = 45, SeatsPerRow = 10 }, // ~450 seats (3-4-3)
                new SeatingConfig { Id = 119, AircraftId = 40, SeatClass = SeatClass.Business, RowCount = 12, SeatsPerRow = 6 }, // ~72 seats (2-2-2 Upper Deck or 2-3-2 Main)
                new SeatingConfig { Id = 120, AircraftId = 40, SeatClass = SeatClass.First, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (1-2-1 or 2-2 Nose)

                // AircraftId = 41, Model = "B744", Description = "Boeing 747-400 pax"
                new SeatingConfig { Id = 121, AircraftId = 41, SeatClass = SeatClass.Economy, RowCount = 48, SeatsPerRow = 10 }, // ~480 seats (3-4-3)
                new SeatingConfig { Id = 122, AircraftId = 41, SeatClass = SeatClass.Business, RowCount = 10, SeatsPerRow = 6 }, // ~60 seats (2-2-2 Upper Deck or 2-3-2/2-2-2 Main)
                new SeatingConfig { Id = 123, AircraftId = 41, SeatClass = SeatClass.First, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (1-2-1 Nose)

                // AircraftId = 42, Model = "B748", Description = "Boeing 747-8 pax"
                new SeatingConfig { Id = 124, AircraftId = 42, SeatClass = SeatClass.Economy, RowCount = 50, SeatsPerRow = 10 }, // ~500 seats (3-4-3)
                new SeatingConfig { Id = 125, AircraftId = 42, SeatClass = SeatClass.Business, RowCount = 14, SeatsPerRow = 6 }, // ~84 seats (2-2-2 Upper/Main Deck)
                new SeatingConfig { Id = 126, AircraftId = 42, SeatClass = SeatClass.First, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (1-2-1 Nose)

                // AircraftId = 43, Model = "N74S", Description = "Boeing 747SP"
                new SeatingConfig { Id = 127, AircraftId = 43, SeatClass = SeatClass.Economy, RowCount = 35, SeatsPerRow = 10 }, // ~350 seats (3-4-3)
                new SeatingConfig { Id = 128, AircraftId = 43, SeatClass = SeatClass.Business, RowCount = 8, SeatsPerRow = 6 }, // ~48 seats (2-2-2 or 2-3-2)
                new SeatingConfig { Id = 129, AircraftId = 43, SeatClass = SeatClass.First, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (1-2-1 or 2-2)

                // AircraftId = 44, Model = "B74R", Description = "Boeing 747SR pax" (Short Range, high density)
                new SeatingConfig { Id = 130, AircraftId = 44, SeatClass = SeatClass.Economy, RowCount = 55, SeatsPerRow = 10 }, // ~550 seats (3-4-3)
                new SeatingConfig { Id = 131, AircraftId = 44, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Often All-Economy)
                new SeatingConfig { Id = 132, AircraftId = 44, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 45, Model = "B752", Description = "Boeing 757-200 pax"
                new SeatingConfig { Id = 133, AircraftId = 45, SeatClass = SeatClass.Economy, RowCount = 30, SeatsPerRow = 6 }, // ~180 seats (3-3)
                new SeatingConfig { Id = 134, AircraftId = 45, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (2-2 Domestic First/Biz)
                new SeatingConfig { Id = 135, AircraftId = 45, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats 

                // AircraftId = 46, Model = "B753", Description = "Boeing 757-300 pax"
                new SeatingConfig { Id = 136, AircraftId = 46, SeatClass = SeatClass.Economy, RowCount = 40, SeatsPerRow = 6 }, // ~240 seats (3-3)
                new SeatingConfig { Id = 137, AircraftId = 46, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (2-2 Domestic First/Biz)
                new SeatingConfig { Id = 138, AircraftId = 46, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 47, Model = "B762", Description = "Boeing 767-200 pax"
                new SeatingConfig { Id = 139, AircraftId = 47, SeatClass = SeatClass.Economy, RowCount = 26, SeatsPerRow = 7 }, // ~182 seats (2-3-2)
                new SeatingConfig { Id = 140, AircraftId = 47, SeatClass = SeatClass.Business, RowCount = 5, SeatsPerRow = 6 }, // ~30 seats (2-2-2 or similar)
                new SeatingConfig { Id = 141, AircraftId = 47, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Rare)

                // AircraftId = 48, Model = "B763", Description = "Boeing 767-300 pax"
                new SeatingConfig { Id = 142, AircraftId = 48, SeatClass = SeatClass.Economy, RowCount = 30, SeatsPerRow = 7 }, // ~210 seats (2-3-2)
                new SeatingConfig { Id = 143, AircraftId = 48, SeatClass = SeatClass.Business, RowCount = 6, SeatsPerRow = 6 }, // ~36 seats (2-2-2 or 1-2-1)
                new SeatingConfig { Id = 144, AircraftId = 48, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Rare)

                // AircraftId = 49, Model = "B764", Description = "Boeing 767-400 pax"
                new SeatingConfig { Id = 145, AircraftId = 49, SeatClass = SeatClass.Economy, RowCount = 36, SeatsPerRow = 7 }, // ~252 seats (2-3-2)
                new SeatingConfig { Id = 146, AircraftId = 49, SeatClass = SeatClass.Business, RowCount = 7, SeatsPerRow = 6 }, // ~42 seats (2-2-2 or 1-2-1)
                new SeatingConfig { Id = 147, AircraftId = 49, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 50, Model = "B772", Description = "Boeing 777-200 pax" (Includes ER/LR variants conceptually)
                new SeatingConfig { Id = 148, AircraftId = 50, SeatClass = SeatClass.Economy, RowCount = 30, SeatsPerRow = 10 }, // ~300 seats (3-4-3 common, some 3-3-3)
                new SeatingConfig { Id = 149, AircraftId = 50, SeatClass = SeatClass.Business, RowCount = 8, SeatsPerRow = 4 }, // ~32 seats (1-2-1 common, older 2-3-2/2-2-2)
                new SeatingConfig { Id = 150, AircraftId = 50, SeatClass = SeatClass.First, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (1-2-1)

                // AircraftId = 51, Model = "B773", Description = "Boeing 777-300 pax" (Non-ER)
                new SeatingConfig { Id = 151, AircraftId = 51, SeatClass = SeatClass.Economy, RowCount = 40, SeatsPerRow = 10 }, // ~400 seats (3-4-3)
                new SeatingConfig { Id = 152, AircraftId = 51, SeatClass = SeatClass.Business, RowCount = 8, SeatsPerRow = 6 }, // ~48 seats (2-3-2 or 2-2-2 more typical for regional)
                new SeatingConfig { Id = 153, AircraftId = 51, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Less common on non-ER)

                // AircraftId = 52, Model = "B77W", Description = "Boeing 777-300ER pax"
                new SeatingConfig { Id = 154, AircraftId = 52, SeatClass = SeatClass.Economy, RowCount = 35, SeatsPerRow = 10 }, // ~350 seats (3-4-3)
                new SeatingConfig { Id = 155, AircraftId = 52, SeatClass = SeatClass.Business, RowCount = 12, SeatsPerRow = 4 }, // ~48 seats (1-2-1)
                new SeatingConfig { Id = 156, AircraftId = 52, SeatClass = SeatClass.First, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (1-2-1)

                // AircraftId = 53, Model = "B78X", Description = "Boeing 787-10 pax"
                new SeatingConfig { Id = 157, AircraftId = 53, SeatClass = SeatClass.Economy, RowCount = 30, SeatsPerRow = 9 }, // ~270 seats (3-3-3)
                new SeatingConfig { Id = 158, AircraftId = 53, SeatClass = SeatClass.Business, RowCount = 10, SeatsPerRow = 4 }, // ~40 seats (1-2-1)
                new SeatingConfig { Id = 159, AircraftId = 53, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Rare)

                // AircraftId = 54, Model = "B788", Description = "Boeing 787-8 pax"
                new SeatingConfig { Id = 160, AircraftId = 54, SeatClass = SeatClass.Economy, RowCount = 22, SeatsPerRow = 9 }, // ~198 seats (3-3-3)
                new SeatingConfig { Id = 161, AircraftId = 54, SeatClass = SeatClass.Business, RowCount = 7, SeatsPerRow = 4 }, // ~28 seats (1-2-1)
                new SeatingConfig { Id = 162, AircraftId = 54, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Rare)

                // AircraftId = 55, Model = "B789", Description = "Boeing 787-9 pax"
                new SeatingConfig { Id = 163, AircraftId = 55, SeatClass = SeatClass.Economy, RowCount = 26, SeatsPerRow = 9 }, // ~234 seats (3-3-3)
                new SeatingConfig { Id = 164, AircraftId = 55, SeatClass = SeatClass.Business, RowCount = 9, SeatsPerRow = 4 }, // ~36 seats (1-2-1)
                new SeatingConfig { Id = 165, AircraftId = 55, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Rare)

                // AircraftId = 56, Model = "B37M", Description = "Boeing 737 MAX 7 pax"
                new SeatingConfig { Id = 166, AircraftId = 56, SeatClass = SeatClass.Economy, RowCount = 22, SeatsPerRow = 6 }, // ~132 seats (3-3)
                new SeatingConfig { Id = 167, AircraftId = 56, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (2-2)
                new SeatingConfig { Id = 168, AircraftId = 56, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 57, Model = "B38M", Description = "Boeing 737 MAX 8 pax"
                new SeatingConfig { Id = 169, AircraftId = 57, SeatClass = SeatClass.Economy, RowCount = 27, SeatsPerRow = 6 }, // ~162 seats (3-3)
                new SeatingConfig { Id = 170, AircraftId = 57, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (2-2)
                new SeatingConfig { Id = 171, AircraftId = 57, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 58, Model = "B39M", Description = "Boeing 737 MAX 9 pax"
                new SeatingConfig { Id = 172, AircraftId = 58, SeatClass = SeatClass.Economy, RowCount = 29, SeatsPerRow = 6 }, // ~174 seats (3-3)
                new SeatingConfig { Id = 173, AircraftId = 58, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (2-2)
                new SeatingConfig { Id = 174, AircraftId = 58, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 59, Model = "AN22", Description = "Antonov AN-22" (Primarily Cargo)
                new SeatingConfig { Id = 175, AircraftId = 59, SeatClass = SeatClass.Economy, RowCount = 7, SeatsPerRow = 4 }, // ~28 seats (Auxiliary/Crew Cabin seating)
                new SeatingConfig { Id = 176, AircraftId = 59, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 177, AircraftId = 59, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 60, Model = "AN26", Description = "Antonov AN-26" (Cargo/Utility focus)
                new SeatingConfig { Id = 178, AircraftId = 60, SeatClass = SeatClass.Economy, RowCount = 10, SeatsPerRow = 4 }, // ~40 seats (2-2, fold-down seating common)
                new SeatingConfig { Id = 179, AircraftId = 60, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 180, AircraftId = 60, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 61, Model = "AN28", Description = "Antonov AN-28 / PZL Miele M-28 Skytruck"
                new SeatingConfig { Id = 181, AircraftId = 61, SeatClass = SeatClass.Economy, RowCount = 6, SeatsPerRow = 3 }, // ~18 seats (1-2)
                new SeatingConfig { Id = 182, AircraftId = 61, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 183, AircraftId = 61, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 62, Model = "AN30", Description = "Antonov AN-30" (Aerial Survey)
                new SeatingConfig { Id = 184, AircraftId = 62, SeatClass = SeatClass.Economy, RowCount = 3, SeatsPerRow = 2 }, // ~6 seats (Operator stations/minimal transport)
                new SeatingConfig { Id = 185, AircraftId = 62, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 186, AircraftId = 62, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 63, Model = "AN32", Description = "Antonov AN-32" (Improved AN-26)
                new SeatingConfig { Id = 187, AircraftId = 63, SeatClass = SeatClass.Economy, RowCount = 12, SeatsPerRow = 4 }, // ~48 seats (2-2, fold-down seating common)
                new SeatingConfig { Id = 188, AircraftId = 63, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 189, AircraftId = 63, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 64, Model = "AN38", Description = "Antonov AN-38"
                new SeatingConfig { Id = 190, AircraftId = 64, SeatClass = SeatClass.Economy, RowCount = 10, SeatsPerRow = 3 }, // ~30 seats (1-2)
                new SeatingConfig { Id = 191, AircraftId = 64, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 192, AircraftId = 64, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 65, Model = "A148", Description = "Antonov AN-148-100"
                new SeatingConfig { Id = 193, AircraftId = 65, SeatClass = SeatClass.Economy, RowCount = 16, SeatsPerRow = 5 }, // ~80 seats (2-3)
                new SeatingConfig { Id = 194, AircraftId = 65, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (2-2)
                new SeatingConfig { Id = 195, AircraftId = 65, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 66, Model = "A30B", Description = "Airbus Industrie A300 pax" (Covers B2/B4)
                new SeatingConfig { Id = 196, AircraftId = 66, SeatClass = SeatClass.Economy, RowCount = 33, SeatsPerRow = 8 }, // ~264 seats (2-4-2)
                new SeatingConfig { Id = 197, AircraftId = 66, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 6 }, // ~24 seats (2-2-2)
                new SeatingConfig { Id = 198, AircraftId = 66, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Less common)

                // AircraftId = 67, Model = "A306", Description = "Airbus Industrie A300-600 pax"
                new SeatingConfig { Id = 199, AircraftId = 67, SeatClass = SeatClass.Economy, RowCount = 34, SeatsPerRow = 8 }, // ~272 seats (2-4-2)
                new SeatingConfig { Id = 200, AircraftId = 67, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 6 }, // ~24 seats (2-2-2)
                new SeatingConfig { Id = 201, AircraftId = 67, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Less common)

                // AircraftId = 68, Model = "A3ST", Description = "Airbus Industrie A300-600ST Beluga Freighter"
                new SeatingConfig { Id = 202, AircraftId = 68, SeatClass = SeatClass.Economy, RowCount = 1, SeatsPerRow = 2 }, // ~2 seats (Minimal jump seats)
                new SeatingConfig { Id = 203, AircraftId = 68, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 204, AircraftId = 68, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 69, Model = "AC68", Description = "Gulfstream/Rockwell (Aero) Commander" (Twin Piston)
                new SeatingConfig { Id = 205, AircraftId = 69, SeatClass = SeatClass.Economy, RowCount = 2, SeatsPerRow = 2 }, // ~4 seats (1-1) Passenger area
                new SeatingConfig { Id = 206, AircraftId = 69, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 207, AircraftId = 69, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 70, Model = "AC90", Description = "Gulfstream/Rockwell (Aero) Turbo Commander" (Turboprop)
                new SeatingConfig { Id = 208, AircraftId = 70, SeatClass = SeatClass.Economy, RowCount = 3, SeatsPerRow = 2 }, // ~6 seats (1-1) Passenger area
                new SeatingConfig { Id = 209, AircraftId = 70, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 210, AircraftId = 70, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 71, Model = "AN24", Description = "Antonov AN-24"
                new SeatingConfig { Id = 211, AircraftId = 71, SeatClass = SeatClass.Economy, RowCount = 12, SeatsPerRow = 4 }, // ~48 seats (2-2)
                new SeatingConfig { Id = 212, AircraftId = 71, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 213, AircraftId = 71, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 72, Model = "AN72", Description = "Antonov AN-72 / AN-74" (STOL Transport)
                new SeatingConfig { Id = 214, AircraftId = 72, SeatClass = SeatClass.Economy, RowCount = 13, SeatsPerRow = 4 }, // ~52 seats (2-2, if pax configured)
                new SeatingConfig { Id = 215, AircraftId = 72, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 216, AircraftId = 72, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 73, Model = "AN12", Description = "Antonov AN-12" (Primarily Cargo)
                new SeatingConfig { Id = 217, AircraftId = 73, SeatClass = SeatClass.Economy, RowCount = 4, SeatsPerRow = 3 }, // ~12 seats (Crew/auxiliary cabin)
                new SeatingConfig { Id = 218, AircraftId = 73, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 219, AircraftId = 73, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 74, Model = "RJ1H", Description = "Avro RJ100 Avroliner"
                new SeatingConfig { Id = 220, AircraftId = 74, SeatClass = SeatClass.Economy, RowCount = 17, SeatsPerRow = 6 }, // ~102 seats (3-3 High density, 2-3 more common)
                new SeatingConfig { Id = 221, AircraftId = 74, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 5 }, // ~10 seats (2-2, or 2-3 with block)
                new SeatingConfig { Id = 222, AircraftId = 74, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 75, Model = "RJ70", Description = "Avro RJ70 Avroliner"
                new SeatingConfig { Id = 223, AircraftId = 75, SeatClass = SeatClass.Economy, RowCount = 12, SeatsPerRow = 5 }, // ~60 seats (2-3)
                new SeatingConfig { Id = 224, AircraftId = 75, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (2-2)
                new SeatingConfig { Id = 225, AircraftId = 75, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 76, Model = "RJ85", Description = "Avro RJ85 Avroliner"
                new SeatingConfig { Id = 226, AircraftId = 76, SeatClass = SeatClass.Economy, RowCount = 14, SeatsPerRow = 6 }, // ~84 seats (3-3 High density, 2-3 more common)
                new SeatingConfig { Id = 227, AircraftId = 76, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 5 }, // ~10 seats (2-2, or 2-3 with block)
                new SeatingConfig { Id = 228, AircraftId = 76, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 77, Model = "AT43", Description = "Aerospatiale/Alenia ATR 42-300 / 320"
                new SeatingConfig { Id = 229, AircraftId = 77, SeatClass = SeatClass.Economy, RowCount = 12, SeatsPerRow = 4 }, // ~48 seats (2-2)
                new SeatingConfig { Id = 230, AircraftId = 77, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 231, AircraftId = 77, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 78, Model = "AT45", Description = "Aerospatiale/Alenia ATR 42-500"
                new SeatingConfig { Id = 232, AircraftId = 78, SeatClass = SeatClass.Economy, RowCount = 12, SeatsPerRow = 4 }, // ~48 seats (2-2)
                new SeatingConfig { Id = 233, AircraftId = 78, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 234, AircraftId = 78, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 79, Model = "AT72", Description = "Aerospatiale/Alenia ATR 72"
                new SeatingConfig { Id = 235, AircraftId = 79, SeatClass = SeatClass.Economy, RowCount = 18, SeatsPerRow = 4 }, // ~72 seats (2-2)
                new SeatingConfig { Id = 236, AircraftId = 79, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 237, AircraftId = 79, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 80, Model = "RX1H", Description = "Avro RJX100" (Project cancelled)
                new SeatingConfig { Id = 238, AircraftId = 80, SeatClass = SeatClass.Economy, RowCount = 18, SeatsPerRow = 5 }, // ~90 seats (2-3) Planned
                new SeatingConfig { Id = 239, AircraftId = 80, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (2-2) Planned
                new SeatingConfig { Id = 240, AircraftId = 80, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 81, Model = "RX85", Description = "Avro RJX85" (Project cancelled)
                new SeatingConfig { Id = 241, AircraftId = 81, SeatClass = SeatClass.Economy, RowCount = 16, SeatsPerRow = 5 }, // ~80 seats (2-3) Planned
                new SeatingConfig { Id = 242, AircraftId = 81, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (2-2) Planned
                new SeatingConfig { Id = 243, AircraftId = 81, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 82, Model = "BA11", Description = "British Aerospace (BAC) One Eleven / RomBAC One Eleven"
                new SeatingConfig { Id = 244, AircraftId = 82, SeatClass = SeatClass.Economy, RowCount = 16, SeatsPerRow = 5 }, // ~80 seats (2-3) (Varies by series)
                new SeatingConfig { Id = 245, AircraftId = 82, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (2-2)
                new SeatingConfig { Id = 246, AircraftId = 82, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 83, Model = "B720", Description = "Boeing 720B pax" (Variant of B707)
                new SeatingConfig { Id = 247, AircraftId = 83, SeatClass = SeatClass.Economy, RowCount = 22, SeatsPerRow = 6 }, // ~132 seats (3-3)
                new SeatingConfig { Id = 248, AircraftId = 83, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (2-2)
                new SeatingConfig { Id = 249, AircraftId = 83, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Often 2-class)

                // AircraftId = 84, Model = "B190", Description = "Beechcraft 1900/1900C/1900D"
                new SeatingConfig { Id = 250, AircraftId = 84, SeatClass = SeatClass.Economy, RowCount = 11, SeatsPerRow = 2 }, // ~22 seats (1-1, one row single)
                new SeatingConfig { Id = 251, AircraftId = 84, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 252, AircraftId = 84, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 85, Model = "BN2P", Description = "Pilatus Britten-Norman BN-2A/B Islander"
                new SeatingConfig { Id = 253, AircraftId = 85, SeatClass = SeatClass.Economy, RowCount = 6, SeatsPerRow = 2 }, // ~12 seats (1-1, front row single) 
                new SeatingConfig { Id = 254, AircraftId = 85, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 255, AircraftId = 85, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 86, Model = "TRIS", Description = "Pilatus Britten-Norman BN-2A Mk III Trislander"
                new SeatingConfig { Id = 256, AircraftId = 86, SeatClass = SeatClass.Economy, RowCount = 10, SeatsPerRow = 2 }, // ~20 seats (1-1, some single seats)
                new SeatingConfig { Id = 257, AircraftId = 86, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 258, AircraftId = 86, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 87, Model = "AJ27", Description = "COMAC ARJ21"
                new SeatingConfig { Id = 259, AircraftId = 87, SeatClass = SeatClass.Economy, RowCount = 16, SeatsPerRow = 5 }, // ~80 seats (2-3)
                new SeatingConfig { Id = 260, AircraftId = 87, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (2-2)
                new SeatingConfig { Id = 261, AircraftId = 87, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 88, Model = "CL60", Description = "Canadair Challenger" (Business Jet Series)
                new SeatingConfig { Id = 262, AircraftId = 88, SeatClass = SeatClass.Economy, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A - Biz Jet)
                new SeatingConfig { Id = 263, AircraftId = 88, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 2 }, // ~8 seats (1-1 Club/Divan) Varies widely
                new SeatingConfig { Id = 264, AircraftId = 88, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 89, Model = "GLEX", Description = "Canadair Global Express" (Business Jet Series)
                new SeatingConfig { Id = 265, AircraftId = 89, SeatClass = SeatClass.Economy, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A - Biz Jet)
                new SeatingConfig { Id = 266, AircraftId = 89, SeatClass = SeatClass.Business, RowCount = 6, SeatsPerRow = 2 }, // ~12 seats (1-1 Club/Divan) Varies widely
                new SeatingConfig { Id = 267, AircraftId = 89, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 90, Model = "NOMA", Description = "Government Aircraft Factories N22B / N24A Nomad"
                new SeatingConfig { Id = 268, AircraftId = 90, SeatClass = SeatClass.Economy, RowCount = 6, SeatsPerRow = 2 }, // ~12 seats (1-1) (N22B)
                new SeatingConfig { Id = 269, AircraftId = 90, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 270, AircraftId = 90, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 91, Model = "CL44", Description = "Canadair CL-44" (Cargo/Pax Swing Tail)
                new SeatingConfig { Id = 271, AircraftId = 91, SeatClass = SeatClass.Economy, RowCount = 27, SeatsPerRow = 6 }, // ~162 seats (3-3) If pax configured
                new SeatingConfig { Id = 272, AircraftId = 91, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 273, AircraftId = 91, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 92, Model = "C750", Description = "Cessna 750 Citation X" (Business Jet)
                new SeatingConfig { Id = 274, AircraftId = 92, SeatClass = SeatClass.Economy, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A - Biz Jet)
                new SeatingConfig { Id = 275, AircraftId = 92, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 2 }, // ~8 seats (1-1 Club) Varies
                new SeatingConfig { Id = 276, AircraftId = 92, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 93, Model = "CRJ1", Description = "Canadair Regional Jet 100"
                new SeatingConfig { Id = 277, AircraftId = 93, SeatClass = SeatClass.Economy, RowCount = 13, SeatsPerRow = 4 }, // ~50 seats (2-2)
                new SeatingConfig { Id = 278, AircraftId = 93, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Generally All-Economy)
                new SeatingConfig { Id = 279, AircraftId = 93, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 94, Model = "CRJ2", Description = "Canadair Regional Jet 200"
                new SeatingConfig { Id = 280, AircraftId = 94, SeatClass = SeatClass.Economy, RowCount = 13, SeatsPerRow = 4 }, // ~50 seats (2-2)
                new SeatingConfig { Id = 281, AircraftId = 94, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Generally All-Economy)
                new SeatingConfig { Id = 282, AircraftId = 94, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 95, Model = "CRJ7", Description = "Canadair Regional Jet 700"
                new SeatingConfig { Id = 283, AircraftId = 95, SeatClass = SeatClass.Economy, RowCount = 15, SeatsPerRow = 4 }, // ~60 seats (2-2)
                new SeatingConfig { Id = 284, AircraftId = 95, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 3 }, // ~6 seats (1-2, often termed First)
                new SeatingConfig { Id = 285, AircraftId = 95, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A, Biz often called First)

                // AircraftId = 96, Model = "CRJ9", Description = "Canadair Regional Jet 900"
                new SeatingConfig { Id = 286, AircraftId = 96, SeatClass = SeatClass.Economy, RowCount = 18, SeatsPerRow = 4 }, // ~72 seats (2-2)
                new SeatingConfig { Id = 287, AircraftId = 96, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 3 }, // ~12 seats (1-2, often termed First)
                new SeatingConfig { Id = 288, AircraftId = 96, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A, Biz often called First)

                // AircraftId = 97, Model = "CRJX", Description = "Canadair Regional Jet 1000"
                new SeatingConfig { Id = 289, AircraftId = 97, SeatClass = SeatClass.Economy, RowCount = 22, SeatsPerRow = 4 }, // ~88 seats (2-2)
                new SeatingConfig { Id = 290, AircraftId = 97, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 3 }, // ~12 seats (1-2, often termed First)
                new SeatingConfig { Id = 291, AircraftId = 97, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A, Biz often called First)

                // AircraftId = 98, Model = "S210", Description = "Aerospatiale (Sud Aviation) Se.210 Caravelle"
                new SeatingConfig { Id = 292, AircraftId = 98, SeatClass = SeatClass.Economy, RowCount = 18, SeatsPerRow = 5 }, // ~90 seats (2-3) Varies by version
                new SeatingConfig { Id = 293, AircraftId = 98, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Typically All-Economy)
                new SeatingConfig { Id = 294, AircraftId = 98, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 99, Model = "C212", Description = "CASA / IPTN 212 Aviocar"
                new SeatingConfig { Id = 295, AircraftId = 99, SeatClass = SeatClass.Economy, RowCount = 10, SeatsPerRow = 3 }, // ~30 seats (1-2) Fold-down seating
                new SeatingConfig { Id = 296, AircraftId = 99, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 297, AircraftId = 99, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 100, Model = "CN35", Description = "CASA / IPTN CN-235"
                new SeatingConfig { Id = 298, AircraftId = 100, SeatClass = SeatClass.Economy, RowCount = 11, SeatsPerRow = 4 }, // ~44 seats (2-2)
                new SeatingConfig { Id = 299, AircraftId = 100, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 300, AircraftId = 100, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 101, Model = "CVLP", Description = "Convair CV-240 pax"
                new SeatingConfig { Id = 301, AircraftId = 101, SeatClass = SeatClass.Economy, RowCount = 10, SeatsPerRow = 4 }, // ~40 seats (2-2)
                new SeatingConfig { Id = 302, AircraftId = 101, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 303, AircraftId = 101, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 102, Model = "CVLT", Description = "Convair CV-580 pax" (Turboprop conversion)
                new SeatingConfig { Id = 304, AircraftId = 102, SeatClass = SeatClass.Economy, RowCount = 13, SeatsPerRow = 4 }, // ~52 seats (2-2)
                new SeatingConfig { Id = 305, AircraftId = 102, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 306, AircraftId = 102, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 103, Model = "DC10", Description = "Douglas DC-10 pax"
                new SeatingConfig { Id = 307, AircraftId = 103, SeatClass = SeatClass.Economy, RowCount = 36, SeatsPerRow = 9 }, // ~324 seats (2-5-2 or 3-4-2)
                new SeatingConfig { Id = 308, AircraftId = 103, SeatClass = SeatClass.Business, RowCount = 6, SeatsPerRow = 6 }, // ~36 seats (2-2-2)
                new SeatingConfig { Id = 309, AircraftId = 103, SeatClass = SeatClass.First, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (2-2 or 1-2-1)

                // AircraftId = 104, Model = "D228", Description = "Fairchild Dornier Do.228"
                new SeatingConfig { Id = 310, AircraftId = 104, SeatClass = SeatClass.Economy, RowCount = 11, SeatsPerRow = 2 }, // ~22 seats (1-1, one row single)
                new SeatingConfig { Id = 311, AircraftId = 104, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 312, AircraftId = 104, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 105, Model = "D328", Description = "Fairchild Dornier Do.328" (Turboprop)
                new SeatingConfig { Id = 313, AircraftId = 105, SeatClass = SeatClass.Economy, RowCount = 12, SeatsPerRow = 3 }, // ~36 seats (1-2)
                new SeatingConfig { Id = 314, AircraftId = 105, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 315, AircraftId = 105, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 106, Model = "DC85", Description = "Douglas DC-8-50 Freighter"
                new SeatingConfig { Id = 316, AircraftId = 106, SeatClass = SeatClass.Economy, RowCount = 1, SeatsPerRow = 4 }, // ~4 seats (Minimal jump seats)
                new SeatingConfig { Id = 317, AircraftId = 106, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 318, AircraftId = 106, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 107, Model = "DC91", Description = "Douglas DC-9-10 pax"
                new SeatingConfig { Id = 319, AircraftId = 107, SeatClass = SeatClass.Economy, RowCount = 16, SeatsPerRow = 5 }, // ~80 seats (2-3)
                new SeatingConfig { Id = 320, AircraftId = 107, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (2-2)
                new SeatingConfig { Id = 321, AircraftId = 107, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 108, Model = "DC3", Description = "Douglas DC-3 pax"
                new SeatingConfig { Id = 322, AircraftId = 108, SeatClass = SeatClass.Economy, RowCount = 7, SeatsPerRow = 4 }, // ~28 seats (2-2 or 1-2) Highly variable
                new SeatingConfig { Id = 323, AircraftId = 108, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 324, AircraftId = 108, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 109, Model = "DC4", Description = "Douglas DC-4 pax"
                new SeatingConfig { Id = 325, AircraftId = 109, SeatClass = SeatClass.Economy, RowCount = 11, SeatsPerRow = 4 }, // ~44 seats (2-2) Can be higher density
                new SeatingConfig { Id = 326, AircraftId = 109, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 327, AircraftId = 109, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 110, Model = "DC6", Description = "Douglas DC6A/B pax"
                new SeatingConfig { Id = 328, AircraftId = 110, SeatClass = SeatClass.Economy, RowCount = 14, SeatsPerRow = 5 }, // ~70 seats (2-3 or 2-2) Varies
                new SeatingConfig { Id = 329, AircraftId = 110, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 330, AircraftId = 110, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 111, Model = "DH8A", Description = "De Havilland Canada DHC-8-100 Dash 8 / 8Q"
                new SeatingConfig { Id = 331, AircraftId = 111, SeatClass = SeatClass.Economy, RowCount = 9, SeatsPerRow = 4 }, // ~36 seats (2-2)
                new SeatingConfig { Id = 332, AircraftId = 111, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 333, AircraftId = 111, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 112, Model = "DH8B", Description = "De Havilland Canada DHC-8-200 Dash 8 / 8Q"
                new SeatingConfig { Id = 334, AircraftId = 112, SeatClass = SeatClass.Economy, RowCount = 9, SeatsPerRow = 4 }, // ~36 seats (2-2)
                new SeatingConfig { Id = 335, AircraftId = 112, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 336, AircraftId = 112, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 113, Model = "DH8C", Description = "De Havilland Canada DHC-8-300 Dash 8 / 8Q"
                new SeatingConfig { Id = 337, AircraftId = 113, SeatClass = SeatClass.Economy, RowCount = 13, SeatsPerRow = 4 }, // ~52 seats (2-2)
                new SeatingConfig { Id = 338, AircraftId = 113, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 339, AircraftId = 113, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 114, Model = "DH8D", Description = "De Havilland Canada DHC-8-400 Dash 8Q"
                new SeatingConfig { Id = 340, AircraftId = 114, SeatClass = SeatClass.Economy, RowCount = 19, SeatsPerRow = 4 }, // ~76 seats (2-2)
                new SeatingConfig { Id = 341, AircraftId = 114, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 342, AircraftId = 114, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 115, Model = "DHC7", Description = "De Havilland Canada DHC-7 Dash 7" (STOL)
                new SeatingConfig { Id = 343, AircraftId = 115, SeatClass = SeatClass.Economy, RowCount = 13, SeatsPerRow = 4 }, // ~52 seats (2-2)
                new SeatingConfig { Id = 344, AircraftId = 115, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 345, AircraftId = 115, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 116, Model = "DHC4", Description = "De Havilland Canada DHC-4 Caribou" (STOL Transport)
                new SeatingConfig { Id = 346, AircraftId = 116, SeatClass = SeatClass.Economy, RowCount = 8, SeatsPerRow = 4 }, // ~32 seats (2-2 troop seats typically)
                new SeatingConfig { Id = 347, AircraftId = 116, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 348, AircraftId = 116, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 117, Model = "DOVE", Description = "De Havilland DH.104 Dove"
                new SeatingConfig { Id = 349, AircraftId = 117, SeatClass = SeatClass.Economy, RowCount = 4, SeatsPerRow = 2 }, // ~8 seats (1-1)
                new SeatingConfig { Id = 350, AircraftId = 117, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 351, AircraftId = 117, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 118, Model = "HERN", Description = "De Havilland DH.114 Heron"
                new SeatingConfig { Id = 352, AircraftId = 118, SeatClass = SeatClass.Economy, RowCount = 7, SeatsPerRow = 2 }, // ~14 seats (1-1)
                new SeatingConfig { Id = 353, AircraftId = 118, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 354, AircraftId = 118, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 119, Model = "DHC3", Description = "De Havilland Canada DHC-3 Turbo Otter"
                new SeatingConfig { Id = 355, AircraftId = 119, SeatClass = SeatClass.Economy, RowCount = 5, SeatsPerRow = 2 }, // ~10 seats (1-1)
                new SeatingConfig { Id = 356, AircraftId = 119, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 357, AircraftId = 119, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 120, Model = "DHC2", Description = "De Havilland Canada DHC-2 Beaver"
                new SeatingConfig { Id = 358, AircraftId = 120, SeatClass = SeatClass.Economy, RowCount = 3, SeatsPerRow = 2 }, // ~6 seats (1-1 Bench or individual)
                new SeatingConfig { Id = 359, AircraftId = 120, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 360, AircraftId = 120, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 121, Model = "DH2T", Description = "De Havilland Canada DHC-2 Turbo-Beaver"
                new SeatingConfig { Id = 361, AircraftId = 121, SeatClass = SeatClass.Economy, RowCount = 3, SeatsPerRow = 2 }, // ~6 seats (1-1 Bench or individual)
                new SeatingConfig { Id = 362, AircraftId = 121, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 363, AircraftId = 121, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 122, Model = "DHC6", Description = "De Havilland Canada DHC-6 Twin Otter"
                new SeatingConfig { Id = 364, AircraftId = 122, SeatClass = SeatClass.Economy, RowCount = 8, SeatsPerRow = 3 }, // ~24 seats (1-2)
                new SeatingConfig { Id = 365, AircraftId = 122, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 366, AircraftId = 122, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 123, Model = "E170", Description = "Embraer 170"
                new SeatingConfig { Id = 367, AircraftId = 123, SeatClass = SeatClass.Economy, RowCount = 16, SeatsPerRow = 4 }, // ~64 seats (2-2)
                new SeatingConfig { Id = 368, AircraftId = 123, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 3 }, // ~6 seats (1-2, often termed First)
                new SeatingConfig { Id = 369, AircraftId = 123, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A, Biz often called First)

                // AircraftId = 124, Model = "E190", Description = "Embraer 190"
                new SeatingConfig { Id = 370, AircraftId = 124, SeatClass = SeatClass.Economy, RowCount = 22, SeatsPerRow = 4 }, // ~88 seats (2-2)
                new SeatingConfig { Id = 371, AircraftId = 124, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 3 }, // ~12 seats (1-2, often termed First)
                new SeatingConfig { Id = 372, AircraftId = 124, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A, Biz often called First)

                // AircraftId = 125, Model = "EC30", Description = "Eurocopter EC.130" (Helicopter)
                new SeatingConfig { Id = 373, AircraftId = 125, SeatClass = SeatClass.Economy, RowCount = 2, SeatsPerRow = 3 }, // ~6 seats (3+3 Bench or individual) Passenger area
                new SeatingConfig { Id = 374, AircraftId = 125, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 375, AircraftId = 125, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 126, Model = "E75S", Description = "Embraer 175 (Short wing)" - Same cabin size as std E175
                new SeatingConfig { Id = 376, AircraftId = 126, SeatClass = SeatClass.Economy, RowCount = 17, SeatsPerRow = 4 }, // ~68 seats (2-2)
                new SeatingConfig { Id = 377, AircraftId = 126, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 3 }, // ~12 seats (1-2, often termed First)
                new SeatingConfig { Id = 378, AircraftId = 126, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A, Biz often called First)

                // AircraftId = 127, Model = "E75L", Description = "Embraer 175 (Long Wing)" - Same cabin size as std E175
                new SeatingConfig { Id = 379, AircraftId = 127, SeatClass = SeatClass.Economy, RowCount = 17, SeatsPerRow = 4 }, // ~68 seats (2-2)
                new SeatingConfig { Id = 380, AircraftId = 127, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 3 }, // ~12 seats (1-2, often termed First)
                new SeatingConfig { Id = 381, AircraftId = 127, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A, Biz often called First)

                // AircraftId = 128, Model = "E195", Description = "Embraer 195"
                new SeatingConfig { Id = 382, AircraftId = 128, SeatClass = SeatClass.Economy, RowCount = 27, SeatsPerRow = 4 }, // ~108 seats (2-2)
                new SeatingConfig { Id = 383, AircraftId = 128, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 3 }, // ~12 seats (1-2, often termed First)
                new SeatingConfig { Id = 384, AircraftId = 128, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A, Biz often called First)

                // AircraftId = 129, Model = "E120", Description = "Embraer EMB.120 Brasilia"
                new SeatingConfig { Id = 385, AircraftId = 129, SeatClass = SeatClass.Economy, RowCount = 10, SeatsPerRow = 3 }, // ~30 seats (1-2)
                new SeatingConfig { Id = 386, AircraftId = 129, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 387, AircraftId = 129, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 130, Model = "E110", Description = "Embraer EMB.110 Bandeirnate"
                new SeatingConfig { Id = 388, AircraftId = 130, SeatClass = SeatClass.Economy, RowCount = 9, SeatsPerRow = 2 }, // ~18 seats (1-1)
                new SeatingConfig { Id = 389, AircraftId = 130, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 390, AircraftId = 130, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 131, Model = "E135", Description = "Embraer RJ135"
                new SeatingConfig { Id = 391, AircraftId = 131, SeatClass = SeatClass.Economy, RowCount = 14, SeatsPerRow = 3 }, // ~42 seats (1-2)
                new SeatingConfig { Id = 392, AircraftId = 131, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 393, AircraftId = 131, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 132, Model = "E35L", Description = "Embraer Legacy 600 / Legacy 650" (Biz Jet based on ERJ135)
                new SeatingConfig { Id = 394, AircraftId = 132, SeatClass = SeatClass.Economy, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A - Biz Jet)
                new SeatingConfig { Id = 395, AircraftId = 132, SeatClass = SeatClass.Business, RowCount = 6, SeatsPerRow = 2 }, // ~12 seats (1-1 Club/Divan) Varies
                new SeatingConfig { Id = 396, AircraftId = 132, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 133, Model = "E145", Description = "Embraer RJ145 Amazon"
                new SeatingConfig { Id = 397, AircraftId = 133, SeatClass = SeatClass.Economy, RowCount = 18, SeatsPerRow = 3 }, // ~54 seats (1-2)
                new SeatingConfig { Id = 398, AircraftId = 133, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 399, AircraftId = 133, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 134, Model = "F28", Description = "Fokker F.28 Fellowship 1000"
                new SeatingConfig { Id = 400, AircraftId = 134, SeatClass = SeatClass.Economy, RowCount = 14, SeatsPerRow = 5 }, // ~70 seats (2-3)
                new SeatingConfig { Id = 401, AircraftId = 134, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Typically All-Economy)
                new SeatingConfig { Id = 402, AircraftId = 134, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 135, Model = "F27", Description = "Fokker F.27 Friendship / Fairchild F.27"
                new SeatingConfig { Id = 403, AircraftId = 135, SeatClass = SeatClass.Economy, RowCount = 11, SeatsPerRow = 4 }, // ~44 seats (2-2) Varies
                new SeatingConfig { Id = 404, AircraftId = 135, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 405, AircraftId = 135, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 136, Model = "F50", Description = "Fokker 50"
                new SeatingConfig { Id = 406, AircraftId = 136, SeatClass = SeatClass.Economy, RowCount = 13, SeatsPerRow = 4 }, // ~52 seats (2-2)
                new SeatingConfig { Id = 407, AircraftId = 136, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 408, AircraftId = 136, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 137, Model = "F70", Description = "Fokker 70"
                new SeatingConfig { Id = 409, AircraftId = 137, SeatClass = SeatClass.Economy, RowCount = 14, SeatsPerRow = 5 }, // ~70 seats (2-3)
                new SeatingConfig { Id = 410, AircraftId = 137, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (2-2)
                new SeatingConfig { Id = 411, AircraftId = 137, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 138, Model = "FH227", Description = "Fairchild FH.227" (Stretched F.27)
                new SeatingConfig { Id = 412, AircraftId = 138, SeatClass = SeatClass.Economy, RowCount = 13, SeatsPerRow = 4 }, // ~52 seats (2-2)
                new SeatingConfig { Id = 413, AircraftId = 138, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 414, AircraftId = 138, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 139, Model = "J328", Description = "Fairchild Dornier 328JET"
                new SeatingConfig { Id = 415, AircraftId = 139, SeatClass = SeatClass.Economy, RowCount = 12, SeatsPerRow = 3 }, // ~36 seats (1-2)
                new SeatingConfig { Id = 416, AircraftId = 139, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 417, AircraftId = 139, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 140, Model = "G73T", Description = "Grumman G.73 Turbo Mallard" (Amphibian)
                new SeatingConfig { Id = 418, AircraftId = 140, SeatClass = SeatClass.Economy, RowCount = 5, SeatsPerRow = 2 }, // ~10 seats (1-1) Passenger area
                new SeatingConfig { Id = 419, AircraftId = 140, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 420, AircraftId = 140, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 141, Model = "G159", Description = "Gulfstream Aerospace G-159 Gulfstream I" (Turboprop Bizliner)
                new SeatingConfig { Id = 421, AircraftId = 141, SeatClass = SeatClass.Economy, RowCount = 6, SeatsPerRow = 3 }, // ~18 seats (1-2) Commuter config possible
                new SeatingConfig { Id = 422, AircraftId = 141, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 2 }, // ~8 seats (1-1) Typical Biz config
                new SeatingConfig { Id = 423, AircraftId = 141, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 142, Model = "COUC", Description = "Helio H-250 Courier / H-295 / 385 Super Courier" (STOL Utility)
                new SeatingConfig { Id = 424, AircraftId = 142, SeatClass = SeatClass.Economy, RowCount = 2, SeatsPerRow = 2 }, // ~4 seats (1-1) Passenger area
                new SeatingConfig { Id = 425, AircraftId = 142, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 426, AircraftId = 142, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 143, Model = "A748", Description = "Hawker Siddeley HS.748"
                new SeatingConfig { Id = 427, AircraftId = 143, SeatClass = SeatClass.Economy, RowCount = 12, SeatsPerRow = 4 }, // ~48 seats (2-2)
                new SeatingConfig { Id = 428, AircraftId = 143, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 429, AircraftId = 143, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 144, Model = "I114", Description = "Ilyushin IL114"
                new SeatingConfig { Id = 430, AircraftId = 144, SeatClass = SeatClass.Economy, RowCount = 16, SeatsPerRow = 4 }, // ~64 seats (2-2)
                new SeatingConfig { Id = 431, AircraftId = 144, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 432, AircraftId = 144, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 145, Model = "IL96", Description = "Ilyushin IL96-300 pax"
                new SeatingConfig { Id = 433, AircraftId = 145, SeatClass = SeatClass.Economy, RowCount = 36, SeatsPerRow = 9 }, // ~324 seats (3-3-3)
                new SeatingConfig { Id = 434, AircraftId = 145, SeatClass = SeatClass.Business, RowCount = 6, SeatsPerRow = 6 }, // ~36 seats (2-2-2)
                new SeatingConfig { Id = 435, AircraftId = 145, SeatClass = SeatClass.First, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (1-2-1 or 2-2)

                // AircraftId = 146, Model = "IL62", Description = "Ilyushin IL62"
                new SeatingConfig { Id = 436, AircraftId = 146, SeatClass = SeatClass.Economy, RowCount = 28, SeatsPerRow = 6 }, // ~168 seats (3-3)
                new SeatingConfig { Id = 437, AircraftId = 146, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 6 }, // ~18 seats (2-2-2 or 3-3 lower pitch)
                new SeatingConfig { Id = 438, AircraftId = 146, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Less common)

                // AircraftId = 147, Model = "IL76", Description = "Ilyushin IL76" (Primarily Cargo)
                new SeatingConfig { Id = 439, AircraftId = 147, SeatClass = SeatClass.Economy, RowCount = 8, SeatsPerRow = 4 }, // ~30 seats (Auxiliary/troop seating)
                new SeatingConfig { Id = 440, AircraftId = 147, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 441, AircraftId = 147, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 148, Model = "IL18", Description = "Ilyushin IL18"
                new SeatingConfig { Id = 442, AircraftId = 148, SeatClass = SeatClass.Economy, RowCount = 26, SeatsPerRow = 5 }, // ~130 seats (2-3) Varies
                new SeatingConfig { Id = 443, AircraftId = 148, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 444, AircraftId = 148, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 149, Model = "JS31", Description = "British Aerospace Jetstream 31"
                new SeatingConfig { Id = 445, AircraftId = 149, SeatClass = SeatClass.Economy, RowCount = 8, SeatsPerRow = 3 }, // ~24 seats (1-2, row 1 single)
                new SeatingConfig { Id = 446, AircraftId = 149, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 447, AircraftId = 149, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 150, Model = "JS32", Description = "British Aerospace Jetstream 32"
                new SeatingConfig { Id = 448, AircraftId = 150, SeatClass = SeatClass.Economy, RowCount = 8, SeatsPerRow = 3 }, // ~24 seats (1-2, row 1 single)
                new SeatingConfig { Id = 449, AircraftId = 150, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 450, AircraftId = 150, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 151, Model = "JS41", Description = "British Aerospace Jetstream 41"
                new SeatingConfig { Id = 451, AircraftId = 151, SeatClass = SeatClass.Economy, RowCount = 10, SeatsPerRow = 3 }, // ~30 seats (1-2, row 1 single)
                new SeatingConfig { Id = 452, AircraftId = 151, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 453, AircraftId = 151, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 152, Model = "JU52", Description = "Junkers Ju52/3M"
                new SeatingConfig { Id = 454, AircraftId = 152, SeatClass = SeatClass.Economy, RowCount = 6, SeatsPerRow = 3 }, // ~18 seats (1-2) Historic config
                new SeatingConfig { Id = 455, AircraftId = 152, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 456, AircraftId = 152, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 153, Model = "L101", Description = "Lockheed L-1011 Tristar pax"
                new SeatingConfig { Id = 457, AircraftId = 153, SeatClass = SeatClass.Economy, RowCount = 36, SeatsPerRow = 9 }, // ~324 seats (2-5-2 or 3-4-2) Varies
                new SeatingConfig { Id = 458, AircraftId = 153, SeatClass = SeatClass.Business, RowCount = 6, SeatsPerRow = 6 }, // ~36 seats (2-2-2)
                new SeatingConfig { Id = 459, AircraftId = 153, SeatClass = SeatClass.First, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (2-2 or similar)

                // AircraftId = 154, Model = "CONI", Description = "Lockheed L-1049 Super Constellation"
                new SeatingConfig { Id = 460, AircraftId = 154, SeatClass = SeatClass.Economy, RowCount = 16, SeatsPerRow = 5 }, // ~80 seats (2-3 or 2-2) Varies widely
                new SeatingConfig { Id = 461, AircraftId = 154, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 462, AircraftId = 154, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 155, Model = "L410", Description = "LET 410"
                new SeatingConfig { Id = 463, AircraftId = 155, SeatClass = SeatClass.Economy, RowCount = 8, SeatsPerRow = 3 }, // ~24 seats (1-2, row 1 single)
                new SeatingConfig { Id = 464, AircraftId = 155, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 465, AircraftId = 155, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 156, Model = "L188", Description = "Lockheed L-188 Electra pax"
                new SeatingConfig { Id = 466, AircraftId = 156, SeatClass = SeatClass.Economy, RowCount = 16, SeatsPerRow = 5 }, // ~80 seats (2-3) Varies
                new SeatingConfig { Id = 467, AircraftId = 156, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 468, AircraftId = 156, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 157, Model = "C130", Description = "Lockheed L-182 / 282 / 382 (L-100) Hercules" (Civilian Cargo)
                new SeatingConfig { Id = 469, AircraftId = 157, SeatClass = SeatClass.Economy, RowCount = 1, SeatsPerRow = 4 }, // ~4 seats (Minimal jump seats)
                new SeatingConfig { Id = 470, AircraftId = 157, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 471, AircraftId = 157, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 158, Model = "MD11", Description = "McDonnell Douglas MD11 pax"
                new SeatingConfig { Id = 472, AircraftId = 158, SeatClass = SeatClass.Economy, RowCount = 38, SeatsPerRow = 9 }, // ~342 seats (2-5-2 or 3-4-2)
                new SeatingConfig { Id = 473, AircraftId = 158, SeatClass = SeatClass.Business, RowCount = 8, SeatsPerRow = 6 }, // ~48 seats (2-2-2)
                new SeatingConfig { Id = 474, AircraftId = 158, SeatClass = SeatClass.First, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (1-2-1 or 2-2)

                // AircraftId = 159, Model = "MD80", Description = "McDonnell Douglas MD80" (Series: MD-81/82/83/88)
                new SeatingConfig { Id = 475, AircraftId = 159, SeatClass = SeatClass.Economy, RowCount = 26, SeatsPerRow = 5 }, // ~130 seats (2-3)
                new SeatingConfig { Id = 476, AircraftId = 159, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (2-2)
                new SeatingConfig { Id = 477, AircraftId = 159, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 160, Model = "B105", Description = "Eurocopter (MBB) Bo.105" (Helicopter)
                new SeatingConfig { Id = 478, AircraftId = 160, SeatClass = SeatClass.Economy, RowCount =2, SeatsPerRow = 3 }, // ~6 seats (Rear bench) Passenger area
                new SeatingConfig { Id = 479, AircraftId = 160, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 480, AircraftId = 160, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 161, Model = "EXPL", Description = "MD Helicopters MD900 Explorer" (Helicopter)
                new SeatingConfig { Id = 481, AircraftId = 161, SeatClass = SeatClass.Economy, RowCount = 2, SeatsPerRow = 3 }, // ~6 seats (Rear club/bench) Passenger area
                new SeatingConfig { Id = 482, AircraftId = 161, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 483, AircraftId = 161, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 162, Model = "MI8", Description = "MIL Mi-8 / Mi-17 / Mi-171 / Mil-172" (Helicopter)
                new SeatingConfig { Id = 484, AircraftId = 162, SeatClass = SeatClass.Economy, RowCount = 8, SeatsPerRow = 3 }, // ~24 seats (Fold-down troop/pax seats) Varies
                new SeatingConfig { Id = 485, AircraftId = 162, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 486, AircraftId = 162, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 163, Model = "MU2", Description = "Mitsubishi Mu-2" (Turboprop Bizliner)
                new SeatingConfig { Id = 487, AircraftId = 163, SeatClass = SeatClass.Economy, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A - Biz Prop)
                new SeatingConfig { Id = 488, AircraftId = 163, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 2 }, // ~6 seats (1-1 Club/Bench) Varies
                new SeatingConfig { Id = 489, AircraftId = 163, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 164, Model = "ND2", Description = "Aerospatiale (Nord) 262"
                new SeatingConfig { Id = 490, AircraftId = 164, SeatClass = SeatClass.Economy, RowCount = 10, SeatsPerRow = 3 }, // ~30 seats (1-2)
                new SeatingConfig { Id = 491, AircraftId = 164, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 492, AircraftId = 164, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 165, Model = "NDC", Description = "Aerospatiale SN.601 Corvette" (Light Jet)
                new SeatingConfig { Id = 493, AircraftId = 165, SeatClass = SeatClass.Economy, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A - Biz Jet)
                new SeatingConfig { Id = 494, AircraftId = 165, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 2 }, // ~6 seats (1-1 Club) Varies
                new SeatingConfig { Id = 495, AircraftId = 165, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 166, Model = "A20N", Description = "Airbus A320-200 Neo"
                new SeatingConfig { Id = 496, AircraftId = 166, SeatClass = SeatClass.Economy, RowCount = 27, SeatsPerRow = 6 }, // ~162 seats (3-3)
                new SeatingConfig { Id = 497, AircraftId = 166, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (2-2)
                new SeatingConfig { Id = 498, AircraftId = 166, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 167, Model = "A330", Description = "Airbus A330 all models" (Using A330-300 as base)
                new SeatingConfig { Id = 499, AircraftId = 167, SeatClass = SeatClass.Economy, RowCount = 36, SeatsPerRow = 8 }, // ~288 seats (2-4-2)
                new SeatingConfig { Id = 500, AircraftId = 167, SeatClass = SeatClass.Business, RowCount = 7, SeatsPerRow = 4 }, // ~28 seats (1-2-1 or 2-2-2) Layout varies greatly
                new SeatingConfig { Id = 501, AircraftId = 167, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Less common than Biz)

                // AircraftId = 168, Model = "A338", Description = "Airbus A330-800 Neo"
                new SeatingConfig { Id = 502, AircraftId = 168, SeatClass = SeatClass.Economy, RowCount = 32, SeatsPerRow = 8 }, // ~256 seats (2-4-2)
                new SeatingConfig { Id = 503, AircraftId = 168, SeatClass = SeatClass.Business, RowCount = 6, SeatsPerRow = 4 }, // ~24 seats (1-2-1)
                new SeatingConfig { Id = 504, AircraftId = 168, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 169, Model = "A339", Description = "Airbus A330-900 Neo"
                new SeatingConfig { Id = 505, AircraftId = 169, SeatClass = SeatClass.Economy, RowCount = 36, SeatsPerRow = 8 }, // ~288 seats (2-4-2, some 3-3-3)
                new SeatingConfig { Id = 506, AircraftId = 169, SeatClass = SeatClass.Business, RowCount = 7, SeatsPerRow = 4 }, // ~28 seats (1-2-1)
                new SeatingConfig { Id = 507, AircraftId = 169, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 170, Model = "A359", Description = "Airbus A350-900"
                new SeatingConfig { Id = 508, AircraftId = 170, SeatClass = SeatClass.Economy, RowCount = 30, SeatsPerRow = 9 }, // ~270 seats (3-3-3)
                new SeatingConfig { Id = 509, AircraftId = 170, SeatClass = SeatClass.Business, RowCount = 10, SeatsPerRow = 4 }, // ~40 seats (1-2-1)
                new SeatingConfig { Id = 510, AircraftId = 170, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Rare)

                // AircraftId = 171, Model = "A140", Description = "Antonov AN-140"
                new SeatingConfig { Id = 511, AircraftId = 171, SeatClass = SeatClass.Economy, RowCount = 13, SeatsPerRow = 4 }, // ~52 seats (2-2)
                new SeatingConfig { Id = 512, AircraftId = 171, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 513, AircraftId = 171, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 172, Model = "A124", Description = "Antonov AN-124 Ruslan" (Primarily Cargo)
                new SeatingConfig { Id = 514, AircraftId = 172, SeatClass = SeatClass.Economy, RowCount = 21, SeatsPerRow = 4 }, // ~84 seats (Upper deck auxiliary/crew cabin capacity)
                new SeatingConfig { Id = 515, AircraftId = 172, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 516, AircraftId = 172, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 173, Model = "A225", Description = "Antonov AN-225" (Cargo)
                new SeatingConfig { Id = 517, AircraftId = 173, SeatClass = SeatClass.Economy, RowCount = 18, SeatsPerRow = 4 }, // ~72 seats (Upper deck crew/auxiliary seating)
                new SeatingConfig { Id = 518, AircraftId = 173, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 519, AircraftId = 173, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 174, AirlineId = 31, Model = "A20N" (EasyJet A320neo)
                new SeatingConfig { Id = 520, AircraftId = 174, SeatClass = SeatClass.Economy, RowCount = 31, SeatsPerRow = 6 }, // ~186 seats (3-3, High Density)
                new SeatingConfig { Id = 521, AircraftId = 174, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 522, AircraftId = 174, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 175, AirlineId = 6, Model = "A20N" (Aegean A320neo)
                new SeatingConfig { Id = 523, AircraftId = 175, SeatClass = SeatClass.Economy, RowCount = 28, SeatsPerRow = 6 }, // ~168 seats (3-3)
                new SeatingConfig { Id = 524, AircraftId = 175, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (Euro Business 2-2)
                new SeatingConfig { Id = 525, AircraftId = 175, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 176, AirlineId = 17, Model = "A320" (Lufthansa A320ceo)
                new SeatingConfig { Id = 526, AircraftId = 176, SeatClass = SeatClass.Economy, RowCount = 26, SeatsPerRow = 6 }, // ~156 seats (3-3)
                new SeatingConfig { Id = 527, AircraftId = 176, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (Euro Business 2-2)
                new SeatingConfig { Id = 528, AircraftId = 176, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 177, AirlineId = 1, Model = "A320" (Air Serbia A320ceo)
                new SeatingConfig { Id = 529, AircraftId = 177, SeatClass = SeatClass.Economy, RowCount = 24, SeatsPerRow = 6 }, // ~144 seats (3-3)
                new SeatingConfig { Id = 530, AircraftId = 177, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (Euro Business 2-2)
                new SeatingConfig { Id = 531, AircraftId = 177, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 178, AirlineId = 13, Model = "A319" (American A319ceo)
                new SeatingConfig { Id = 532, AircraftId = 178, SeatClass = SeatClass.Economy, RowCount = 20, SeatsPerRow = 6 }, // ~120 seats (3-3)
                new SeatingConfig { Id = 533, AircraftId = 178, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Called First)
                new SeatingConfig { Id = 534, AircraftId = 178, SeatClass = SeatClass.First, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (Domestic First 2-2)

                // AircraftId = 179, AirlineId = 15, Model = "A319" (United A319ceo)
                new SeatingConfig { Id = 535, AircraftId = 179, SeatClass = SeatClass.Economy, RowCount = 20, SeatsPerRow = 6 }, // ~120 seats (3-3)
                new SeatingConfig { Id = 536, AircraftId = 179, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Called First)
                new SeatingConfig { Id = 537, AircraftId = 179, SeatClass = SeatClass.First, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (Domestic First 2-2)

                // AircraftId = 180, AirlineId = 12, Model = "A21N" (Turkish A321neo)
                new SeatingConfig { Id = 538, AircraftId = 180, SeatClass = SeatClass.Economy, RowCount = 27, SeatsPerRow = 6 }, // ~162 seats (3-3)
                new SeatingConfig { Id = 539, AircraftId = 180, SeatClass = SeatClass.Business, RowCount = 5, SeatsPerRow = 4 }, // ~20 seats (Business 2-2)
                new SeatingConfig { Id = 540, AircraftId = 180, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 181, AirlineId = 14, Model = "A321" (Delta A321ceo)
                new SeatingConfig { Id = 541, AircraftId = 181, SeatClass = SeatClass.Economy, RowCount = 28, SeatsPerRow = 6 }, // ~168 seats (3-3)
                new SeatingConfig { Id = 542, AircraftId = 181, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Called First)
                new SeatingConfig { Id = 543, AircraftId = 181, SeatClass = SeatClass.First, RowCount = 5, SeatsPerRow = 4 }, // ~20 seats (Domestic First 2-2)

                // AircraftId = 182, AirlineId = 18, Model = "A320" (British Airways A320ceo)
                new SeatingConfig { Id = 544, AircraftId = 182, SeatClass = SeatClass.Economy, RowCount = 27, SeatsPerRow = 6 }, // ~162 seats (3-3)
                new SeatingConfig { Id = 545, AircraftId = 182, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (Euro Business 2-2)
                new SeatingConfig { Id = 546, AircraftId = 182, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 183, AirlineId = 29, Model = "A319" (Air Canada A319ceo)
                new SeatingConfig { Id = 547, AircraftId = 183, SeatClass = SeatClass.Economy, RowCount = 18, SeatsPerRow = 6 }, // ~108 seats (3-3)
                new SeatingConfig { Id = 548, AircraftId = 183, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (Business 2-2)
                new SeatingConfig { Id = 549, AircraftId = 183, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 184, AirlineId = 30, Model = "B738" (Ryanair 737-800)
                new SeatingConfig { Id = 550, AircraftId = 184, SeatClass = SeatClass.Economy, RowCount = 31, SeatsPerRow = 6 }, // ~186 seats (3-3, High Density - typically 189)
                new SeatingConfig { Id = 551, AircraftId = 184, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 552, AircraftId = 184, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 185, AirlineId = 13, Model = "B738" (American 737-800)
                new SeatingConfig { Id = 553, AircraftId = 185, SeatClass = SeatClass.Economy, RowCount = 26, SeatsPerRow = 6 }, // ~156 seats (3-3)
                new SeatingConfig { Id = 554, AircraftId = 185, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Called First)
                new SeatingConfig { Id = 555, AircraftId = 185, SeatClass = SeatClass.First, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (Domestic First 2-2)

                // AircraftId = 186, AirlineId = 15, Model = "B738" (United 737-800)
                new SeatingConfig { Id = 556, AircraftId = 186, SeatClass = SeatClass.Economy, RowCount = 25, SeatsPerRow = 6 }, // ~150 seats (3-3)
                new SeatingConfig { Id = 557, AircraftId = 186, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Called First)
                new SeatingConfig { Id = 558, AircraftId = 186, SeatClass = SeatClass.First, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (Domestic First 2-2)

                // AircraftId = 187, AirlineId = 19, Model = "B38M" (KLM/Transavia 737 MAX 8)
                new SeatingConfig { Id = 559, AircraftId = 187, SeatClass = SeatClass.Economy, RowCount = 31, SeatsPerRow = 6 }, // ~186 seats (3-3, Often all-economy)
                new SeatingConfig { Id = 560, AircraftId = 187, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Assume All-Econ for Transavia config)
                new SeatingConfig { Id = 561, AircraftId = 187, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 188, AirlineId = 12, Model = "B38M" (Turkish 737 MAX 8)
                new SeatingConfig { Id = 562, AircraftId = 188, SeatClass = SeatClass.Economy, RowCount = 23, SeatsPerRow = 6 }, // ~138 seats (3-3)
                new SeatingConfig { Id = 563, AircraftId = 188, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (Business 2-2)
                new SeatingConfig { Id = 564, AircraftId = 188, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 189, AirlineId = 14, Model = "B737" (Delta 737-700)
                new SeatingConfig { Id = 565, AircraftId = 189, SeatClass = SeatClass.Economy, RowCount = 19, SeatsPerRow = 6 }, // ~114 seats (3-3)
                new SeatingConfig { Id = 566, AircraftId = 189, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Called First)
                new SeatingConfig { Id = 567, AircraftId = 189, SeatClass = SeatClass.First, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (Domestic First 2-2)

                // AircraftId = 190, AirlineId = 15, Model = "B739" (United 737-900ER)
                new SeatingConfig { Id = 568, AircraftId = 190, SeatClass = SeatClass.Economy, RowCount = 27, SeatsPerRow = 6 }, // ~162 seats (3-3)
                new SeatingConfig { Id = 569, AircraftId = 190, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Called First)
                new SeatingConfig { Id = 570, AircraftId = 190, SeatClass = SeatClass.First, RowCount = 5, SeatsPerRow = 4 }, // ~20 seats (Domestic First 2-2)

                // AircraftId = 191, AirlineId = 29, Model = "B39M" (Air Canada 737 MAX 9)
                new SeatingConfig { Id = 571, AircraftId = 191, SeatClass = SeatClass.Economy, RowCount = 26, SeatsPerRow = 6 }, // ~156 seats (3-3)
                new SeatingConfig { Id = 572, AircraftId = 191, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (Business 2-2)
                new SeatingConfig { Id = 573, AircraftId = 191, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 192, AirlineId = 24, Model = "B738" (Qantas 737-800)
                new SeatingConfig { Id = 574, AircraftId = 192, SeatClass = SeatClass.Economy, RowCount = 27, SeatsPerRow = 6 }, // ~162 seats (3-3)
                new SeatingConfig { Id = 575, AircraftId = 192, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (Business 2-2)
                new SeatingConfig { Id = 576, AircraftId = 192, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 193, AirlineId = 26, Model = "B38M" (Ethiopian 737 MAX 8)
                new SeatingConfig { Id = 577, AircraftId = 193, SeatClass = SeatClass.Economy, RowCount = 24, SeatsPerRow = 6 }, // ~144 seats (3-3)
                new SeatingConfig { Id = 578, AircraftId = 193, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (Business 2-2)
                new SeatingConfig { Id = 579, AircraftId = 193, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 194, AirlineId = 30, Model = "B738" (Ryanair 737-800)
                new SeatingConfig { Id = 580, AircraftId = 194, SeatClass = SeatClass.Economy, RowCount = 31, SeatsPerRow = 6 }, // ~186 seats (3-3, High Density - typically 189)
                new SeatingConfig { Id = 581, AircraftId = 194, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 582, AircraftId = 194, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 195, AirlineId = 30, Model = "B738" (Ryanair 737-800)
                new SeatingConfig { Id = 583, AircraftId = 195, SeatClass = SeatClass.Economy, RowCount = 31, SeatsPerRow = 6 }, // ~186 seats (3-3, High Density - typically 189)
                new SeatingConfig { Id = 584, AircraftId = 195, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 585, AircraftId = 195, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 196, AirlineId = 30, Model = "B38M" (Ryanair 737 MAX 8 200)
                new SeatingConfig { Id = 586, AircraftId = 196, SeatClass = SeatClass.Economy, RowCount = 33, SeatsPerRow = 6 }, // ~197 seats (3-3, High Density MAX 8 200)
                new SeatingConfig { Id = 587, AircraftId = 196, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 588, AircraftId = 196, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 197, AirlineId = 31, Model = "A319" (EasyJet A319)
                new SeatingConfig { Id = 589, AircraftId = 197, SeatClass = SeatClass.Economy, RowCount = 26, SeatsPerRow = 6 }, // ~156 seats (3-3, High Density)
                new SeatingConfig { Id = 590, AircraftId = 197, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 591, AircraftId = 197, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 198, AirlineId = 31, Model = "A320" (EasyJet A320ceo)
                new SeatingConfig { Id = 592, AircraftId = 198, SeatClass = SeatClass.Economy, RowCount = 31, SeatsPerRow = 6 }, // ~186 seats (3-3, High Density)
                new SeatingConfig { Id = 593, AircraftId = 198, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 594, AircraftId = 198, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 199, AirlineId = 31, Model = "A21N" (EasyJet A321neo)
                new SeatingConfig { Id = 595, AircraftId = 199, SeatClass = SeatClass.Economy, RowCount = 39, SeatsPerRow = 6 }, // ~234 seats (3-3, High Density)
                new SeatingConfig { Id = 596, AircraftId = 199, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 597, AircraftId = 199, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 200, AirlineId = 13, Model = "A320" (American A320ceo)
                new SeatingConfig { Id = 598, AircraftId = 200, SeatClass = SeatClass.Economy, RowCount = 23, SeatsPerRow = 6 }, // ~138 seats (3-3)
                new SeatingConfig { Id = 599, AircraftId = 200, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Called First)
                new SeatingConfig { Id = 600, AircraftId = 200, SeatClass = SeatClass.First, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (Domestic First 2-2)

                // AircraftId = 201, AirlineId = 13, Model = "A321" (American A321ceo)
                new SeatingConfig { Id = 601, AircraftId = 201, SeatClass = SeatClass.Economy, RowCount = 28, SeatsPerRow = 6 }, // ~168 seats (3-3)
                new SeatingConfig { Id = 602, AircraftId = 201, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Called First)
                new SeatingConfig { Id = 603, AircraftId = 201, SeatClass = SeatClass.First, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (Domestic First 2-2)

                // AircraftId = 202, AirlineId = 13, Model = "A21N" (American A321neo)
                new SeatingConfig { Id = 604, AircraftId = 202, SeatClass = SeatClass.Economy, RowCount = 30, SeatsPerRow = 6 }, // ~180 seats (3-3)
                new SeatingConfig { Id = 605, AircraftId = 202, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Called First)
                new SeatingConfig { Id = 606, AircraftId = 202, SeatClass = SeatClass.First, RowCount = 5, SeatsPerRow = 4 }, // ~20 seats (Domestic First 2-2)

                // AircraftId = 203, AirlineId = 14, Model = "A320" (Delta A320ceo)
                new SeatingConfig { Id = 607, AircraftId = 203, SeatClass = SeatClass.Economy, RowCount = 24, SeatsPerRow = 6 }, // ~144 seats (3-3)
                new SeatingConfig { Id = 608, AircraftId = 203, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Called First)
                new SeatingConfig { Id = 609, AircraftId = 203, SeatClass = SeatClass.First, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (Domestic First 2-2)

                // AircraftId = 204, AirlineId = 14, Model = "A20N" (Delta A321neo - representing as A20N for model variety)
                new SeatingConfig { Id = 610, AircraftId = 204, SeatClass = SeatClass.Economy, RowCount = 29, SeatsPerRow = 6 }, // ~174 seats (3-3)
                new SeatingConfig { Id = 611, AircraftId = 204, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Called First)
                new SeatingConfig { Id = 612, AircraftId = 204, SeatClass = SeatClass.First, RowCount = 5, SeatsPerRow = 4 }, // ~20 seats (Domestic First 2-2)

                // AircraftId = 205, AirlineId = 14, Model = "B738" (Delta 737-800)
                new SeatingConfig { Id = 613, AircraftId = 205, SeatClass = SeatClass.Economy, RowCount = 25, SeatsPerRow = 6 }, // ~150 seats (3-3)
                new SeatingConfig { Id = 614, AircraftId = 205, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Called First)
                new SeatingConfig { Id = 615, AircraftId = 205, SeatClass = SeatClass.First, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (Domestic First 2-2)

                // AircraftId = 206, AirlineId = 15, Model = "B737" (United 737-700)
                new SeatingConfig { Id = 616, AircraftId = 206, SeatClass = SeatClass.Economy, RowCount = 19, SeatsPerRow = 6 }, // ~114 seats (3-3)
                new SeatingConfig { Id = 617, AircraftId = 206, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Called First)
                new SeatingConfig { Id = 618, AircraftId = 206, SeatClass = SeatClass.First, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (Domestic First 2-2)

                // AircraftId = 207, AirlineId = 15, Model = "A320" (United A320ceo)
                new SeatingConfig { Id = 619, AircraftId = 207, SeatClass = SeatClass.Economy, RowCount = 23, SeatsPerRow = 6 }, // ~138 seats (3-3)
                new SeatingConfig { Id = 620, AircraftId = 207, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Called First)
                new SeatingConfig { Id = 621, AircraftId = 207, SeatClass = SeatClass.First, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (Domestic First 2-2)

                // AircraftId = 208, AirlineId = 15, Model = "B38M" (United 737 MAX 8)
                new SeatingConfig { Id = 622, AircraftId = 208, SeatClass = SeatClass.Economy, RowCount = 25, SeatsPerRow = 6 }, // ~150 seats (3-3)
                new SeatingConfig { Id = 623, AircraftId = 208, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Called First)
                new SeatingConfig { Id = 624, AircraftId = 208, SeatClass = SeatClass.First, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (Domestic First 2-2)

                // AircraftId = 209, AirlineId = 12, Model = "B738" (Turkish 737-800)
                new SeatingConfig { Id = 625, AircraftId = 209, SeatClass = SeatClass.Economy, RowCount = 23, SeatsPerRow = 6 }, // ~138 seats (3-3)
                new SeatingConfig { Id = 626, AircraftId = 209, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (Business 2-2)
                new SeatingConfig { Id = 627, AircraftId = 209, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 210, AirlineId = 12, Model = "A320" (Turkish A320ceo)
                new SeatingConfig { Id = 628, AircraftId = 210, SeatClass = SeatClass.Economy, RowCount = 23, SeatsPerRow = 6 }, // ~138 seats (3-3)
                new SeatingConfig { Id = 629, AircraftId = 210, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (Business 2-2)
                new SeatingConfig { Id = 630, AircraftId = 210, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 211, AirlineId = 12, Model = "A321" (Turkish A321ceo)
                new SeatingConfig { Id = 631, AircraftId = 211, SeatClass = SeatClass.Economy, RowCount = 28, SeatsPerRow = 6 }, // ~168 seats (3-3)
                new SeatingConfig { Id = 632, AircraftId = 211, SeatClass = SeatClass.Business, RowCount = 5, SeatsPerRow = 4 }, // ~20 seats (Business 2-2)
                new SeatingConfig { Id = 633, AircraftId = 211, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 212, AirlineId = 17, Model = "A319" (Lufthansa A319ceo)
                new SeatingConfig { Id = 634, AircraftId = 212, SeatClass = SeatClass.Economy, RowCount = 21, SeatsPerRow = 6 }, // ~126 seats (3-3)
                new SeatingConfig { Id = 635, AircraftId = 212, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (Euro Business 2-2)
                new SeatingConfig { Id = 636, AircraftId = 212, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 213, AirlineId = 17, Model = "A20N" (Lufthansa A320neo)
                new SeatingConfig { Id = 637, AircraftId = 213, SeatClass = SeatClass.Economy, RowCount = 28, SeatsPerRow = 6 }, // ~168 seats (3-3)
                new SeatingConfig { Id = 638, AircraftId = 213, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (Euro Business 2-2)
                new SeatingConfig { Id = 639, AircraftId = 213, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 214, AirlineId = 17, Model = "A21N" (Lufthansa A321neo)
                new SeatingConfig { Id = 640, AircraftId = 214, SeatClass = SeatClass.Economy, RowCount = 34, SeatsPerRow = 6 }, // ~204 seats (3-3)
                new SeatingConfig { Id = 641, AircraftId = 214, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (Euro Business 2-2)
                new SeatingConfig { Id = 642, AircraftId = 214, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 215, AirlineId = 16, Model = "A319" (Air France A319ceo)
                new SeatingConfig { Id = 643, AircraftId = 215, SeatClass = SeatClass.Economy, RowCount = 22, SeatsPerRow = 6 }, // ~132 seats (3-3)
                new SeatingConfig { Id = 644, AircraftId = 215, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (Euro Business 2-2)
                new SeatingConfig { Id = 645, AircraftId = 215, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 216, AirlineId = 16, Model = "A320" (Air France A320ceo)
                new SeatingConfig { Id = 646, AircraftId = 216, SeatClass = SeatClass.Economy, RowCount = 27, SeatsPerRow = 6 }, // ~162 seats (3-3)
                new SeatingConfig { Id = 647, AircraftId = 216, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (Euro Business 2-2)
                new SeatingConfig { Id = 648, AircraftId = 216, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 217, AirlineId = 16, Model = "A321" (Air France A321ceo)
                new SeatingConfig { Id = 649, AircraftId = 217, SeatClass = SeatClass.Economy, RowCount = 33, SeatsPerRow = 6 }, // ~198 seats (3-3)
                new SeatingConfig { Id = 650, AircraftId = 217, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (Often All-Econ or very flexible Biz)
                new SeatingConfig { Id = 651, AircraftId = 217, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 218, AirlineId = 18, Model = "A319" (British Airways A319ceo)
                new SeatingConfig { Id = 652, AircraftId = 218, SeatClass = SeatClass.Economy, RowCount = 22, SeatsPerRow = 6 }, // ~132 seats (3-3)
                new SeatingConfig { Id = 653, AircraftId = 218, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (Euro Business 2-2)
                new SeatingConfig { Id = 654, AircraftId = 218, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 219, AirlineId = 18, Model = "A20N" (British Airways A320neo)
                new SeatingConfig { Id = 655, AircraftId = 219, SeatClass = SeatClass.Economy, RowCount = 28, SeatsPerRow = 6 }, // ~168 seats (3-3)
                new SeatingConfig { Id = 656, AircraftId = 219, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (Euro Business 2-2)
                new SeatingConfig { Id = 657, AircraftId = 219, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 220, AirlineId = 18, Model = "A21N" (British Airways A321neo)
                new SeatingConfig { Id = 658, AircraftId = 220, SeatClass = SeatClass.Economy, RowCount = 35, SeatsPerRow = 6 }, // ~210 seats (3-3)
                new SeatingConfig { Id = 659, AircraftId = 220, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (Euro Business 2-2)
                new SeatingConfig { Id = 660, AircraftId = 220, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 221, AirlineId = 19, Model = "B737" (KLM 737-700)
                new SeatingConfig { Id = 661, AircraftId = 221, SeatClass = SeatClass.Economy, RowCount = 20, SeatsPerRow = 6 }, // ~120 seats (3-3)
                new SeatingConfig { Id = 662, AircraftId = 221, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (Euro Business 2-2)
                new SeatingConfig { Id = 663, AircraftId = 221, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 222, AirlineId = 19, Model = "B738" (KLM 737-800)
                new SeatingConfig { Id = 664, AircraftId = 222, SeatClass = SeatClass.Economy, RowCount = 28, SeatsPerRow = 6 }, // ~168 seats (3-3)
                new SeatingConfig { Id = 665, AircraftId = 222, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (Euro Business 2-2)
                new SeatingConfig { Id = 666, AircraftId = 222, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 223, AirlineId = 19, Model = "B739" (KLM 737-900)
                new SeatingConfig { Id = 667, AircraftId = 223, SeatClass = SeatClass.Economy, RowCount = 30, SeatsPerRow = 6 }, // ~180 seats (3-3)
                new SeatingConfig { Id = 668, AircraftId = 223, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (Euro Business 2-2)
                new SeatingConfig { Id = 669, AircraftId = 223, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 224, AirlineId = 6, Model = "A320" (Aegean A320ceo)
                new SeatingConfig { Id = 670, AircraftId = 224, SeatClass = SeatClass.Economy, RowCount = 27, SeatsPerRow = 6 }, // ~162 seats (3-3)
                new SeatingConfig { Id = 671, AircraftId = 224, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (Euro Business 2-2)
                new SeatingConfig { Id = 672, AircraftId = 224, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 225, AirlineId = 6, Model = "A321" (Aegean A321ceo)
                new SeatingConfig { Id = 673, AircraftId = 225, SeatClass = SeatClass.Economy, RowCount = 34, SeatsPerRow = 6 }, // ~204 seats (3-3)
                new SeatingConfig { Id = 674, AircraftId = 225, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (Euro Business 2-2)
                new SeatingConfig { Id = 675, AircraftId = 225, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 226, AirlineId = 28, Model = "B738" (Air China 737-800)
                new SeatingConfig { Id = 676, AircraftId = 226, SeatClass = SeatClass.Economy, RowCount = 26, SeatsPerRow = 6 }, // ~156 seats (3-3)
                new SeatingConfig { Id = 677, AircraftId = 226, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (Domestic Business 2-2)
                new SeatingConfig { Id = 678, AircraftId = 226, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 227, AirlineId = 28, Model = "A319" (Air China A319ceo)
                new SeatingConfig { Id = 679, AircraftId = 227, SeatClass = SeatClass.Economy, RowCount = 20, SeatsPerRow = 6 }, // ~120 seats (3-3)
                new SeatingConfig { Id = 680, AircraftId = 227, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (Domestic Business 2-2)
                new SeatingConfig { Id = 681, AircraftId = 227, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 228, AirlineId = 28, Model = "A321" (Air China A321ceo)
                new SeatingConfig { Id = 682, AircraftId = 228, SeatClass = SeatClass.Economy, RowCount = 29, SeatsPerRow = 6 }, // ~174 seats (3-3)
                new SeatingConfig { Id = 683, AircraftId = 228, SeatClass = SeatClass.Business, RowCount = 3, SeatsPerRow = 4 }, // ~12 seats (Domestic Business 2-2)
                new SeatingConfig { Id = 684, AircraftId = 228, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 229, AirlineId = 29, Model = "B738" (Air Canada 737 MAX 8)
                new SeatingConfig { Id = 685, AircraftId = 229, SeatClass = SeatClass.Economy, RowCount = 25, SeatsPerRow = 6 }, // ~150 seats (3-3)
                new SeatingConfig { Id = 686, AircraftId = 229, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (Business 2-2)
                new SeatingConfig { Id = 687, AircraftId = 229, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 230, AirlineId = 29, Model = "A321" (Air Canada A321ceo)
                new SeatingConfig { Id = 688, AircraftId = 230, SeatClass = SeatClass.Economy, RowCount = 29, SeatsPerRow = 6 }, // ~174 seats (3-3)
                new SeatingConfig { Id = 689, AircraftId = 230, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (Business 2-2)
                new SeatingConfig { Id = 690, AircraftId = 230, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 231, AirlineId = 10, Model = "A320" (Air Arabia Egypt A320ceo)
                new SeatingConfig { Id = 691, AircraftId = 231, SeatClass = SeatClass.Economy, RowCount = 29, SeatsPerRow = 6 }, // ~174 seats (3-3, All Economy LCC)
                new SeatingConfig { Id = 692, AircraftId = 231, SeatClass = SeatClass.Business, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)
                new SeatingConfig { Id = 693, AircraftId = 231, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 232, AirlineId = 42, Model = "A320" (Nile Air A320ceo)
                new SeatingConfig { Id = 694, AircraftId = 232, SeatClass = SeatClass.Economy, RowCount = 25, SeatsPerRow = 6 }, // ~150 seats (3-3)
                new SeatingConfig { Id = 695, AircraftId = 232, SeatClass = SeatClass.Business, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (Business 2-2)
                new SeatingConfig { Id = 696, AircraftId = 232, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                // AircraftId = 233, AirlineId = 43, Model = "A319" (South African Airways A319ceo)
                new SeatingConfig { Id = 697, AircraftId = 233, SeatClass = SeatClass.Economy, RowCount = 19, SeatsPerRow = 6 }, // ~114 seats (3-3)
                new SeatingConfig { Id = 698, AircraftId = 233, SeatClass = SeatClass.Business, RowCount = 4, SeatsPerRow = 4 }, // ~16 seats (Business 2-2)
                new SeatingConfig { Id = 699, AircraftId = 233, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (N/A)

                 new SeatingConfig { Id = 700, AircraftId = 234, SeatClass = SeatClass.Economy, RowCount = 40, SeatsPerRow = 10 }, // ~400 seats (3-4-3 Main Deck)
                 new SeatingConfig { Id = 701, AircraftId = 234, SeatClass = SeatClass.Business, RowCount = 19, SeatsPerRow = 4 }, // ~76 seats (1-2-1 Upper Deck)
                 new SeatingConfig { Id = 702, AircraftId = 234, SeatClass = SeatClass.First, RowCount = 4, SeatsPerRow = 4 }, // ~14-16 seats (1-2-1 Suites)

                 // AircraftId = 235, AirlineId = 20, Model = "A388" (Emirates A380 - Higher Density Config)
                 new SeatingConfig { Id = 703, AircraftId = 235, SeatClass = SeatClass.Economy, RowCount = 56, SeatsPerRow = 10 }, // ~560 seats (3-4-3 Main + Upper Rear Econ)
                 new SeatingConfig { Id = 704, AircraftId = 235, SeatClass = SeatClass.Business, RowCount = 14, SeatsPerRow = 4 }, // ~56 seats (1-2-1 Upper Deck)
                 new SeatingConfig { Id = 705, AircraftId = 235, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (2-Class Config)

                 // AircraftId = 236, AirlineId = 20, Model = "B77W" (Emirates 777-300ER - 3 Class)
                 new SeatingConfig { Id = 706, AircraftId = 236, SeatClass = SeatClass.Economy, RowCount = 34, SeatsPerRow = 10 }, // ~340 seats (3-4-3)
                 new SeatingConfig { Id = 707, AircraftId = 236, SeatClass = SeatClass.Business, RowCount = 7, SeatsPerRow = 6 }, // ~42 seats (2-3-2 Older Lie-Flat)
                 new SeatingConfig { Id = 708, AircraftId = 236, SeatClass = SeatClass.First, RowCount = 2, SeatsPerRow = 4 }, // ~8 seats (1-2-1 Suites)

                 // AircraftId = 237, AirlineId = 20, Model = "B77W" (Emirates 777-300ER - High Density 2 Class)
                 new SeatingConfig { Id = 709, AircraftId = 237, SeatClass = SeatClass.Economy, RowCount = 44, SeatsPerRow = 10 }, // ~440 seats (3-4-3)
                 new SeatingConfig { Id = 710, AircraftId = 237, SeatClass = SeatClass.Business, RowCount = 7, SeatsPerRow = 6 }, // ~42 seats (2-3-2 Older Lie-Flat)
                 new SeatingConfig { Id = 711, AircraftId = 237, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (2-Class Config)

                 // AircraftId = 238, AirlineId = 20, Model = "B772" (Emirates 777-200LR - 2 Class)
                 new SeatingConfig { Id = 712, AircraftId = 238, SeatClass = SeatClass.Economy, RowCount = 32, SeatsPerRow = 10 }, // ~320 seats (3-4-3)
                 new SeatingConfig { Id = 713, AircraftId = 238, SeatClass = SeatClass.Business, RowCount = 6, SeatsPerRow = 6 }, // ~36 seats (2-2-2 Newer Lie-Flat)
                 new SeatingConfig { Id = 714, AircraftId = 238, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (2-Class Config)

                 // AircraftId = 239, AirlineId = 21, Model = "A35K" (Qatar A350-1000)
                 new SeatingConfig { Id = 715, AircraftId = 239, SeatClass = SeatClass.Economy, RowCount = 32, SeatsPerRow = 9 }, // ~281 seats (3-3-3) (Economy count adjusted for Qsuite)
                 new SeatingConfig { Id = 716, AircraftId = 239, SeatClass = SeatClass.Business, RowCount = 12, SeatsPerRow = 4 }, // ~46 seats (Qsuite 1-2-1 Staggered)
                 new SeatingConfig { Id = 717, AircraftId = 239, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (No First on A350)

                 // AircraftId = 240, AirlineId = 21, Model = "A359" (Qatar A350-900)
                 new SeatingConfig { Id = 718, AircraftId = 240, SeatClass = SeatClass.Economy, RowCount = 28, SeatsPerRow = 9 }, // ~252 seats (3-3-3)
                 new SeatingConfig { Id = 719, AircraftId = 240, SeatClass = SeatClass.Business, RowCount = 9, SeatsPerRow = 4 }, // ~36 seats (Qsuite 1-2-1 Staggered)
                 new SeatingConfig { Id = 720, AircraftId = 240, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (No First on A350)

                 // AircraftId = 241, AirlineId = 21, Model = "B77W" (Qatar 777-300ER with Qsuite)
                 new SeatingConfig { Id = 721, AircraftId = 241, SeatClass = SeatClass.Economy, RowCount = 36, SeatsPerRow = 9 }, // ~324 seats (3-3-3 common config w/ Qsuite) (Can be 3-4-3 on older)
                 new SeatingConfig { Id = 722, AircraftId = 241, SeatClass = SeatClass.Business, RowCount = 11, SeatsPerRow = 4 }, // ~44 seats (Qsuite 1-2-1 Staggered)
                 new SeatingConfig { Id = 723, AircraftId = 241, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (No First on 777)

                 // AircraftId = 242, AirlineId = 21, Model = "B789" (Qatar 787-9)
                 new SeatingConfig { Id = 724, AircraftId = 242, SeatClass = SeatClass.Economy, RowCount = 32, SeatsPerRow = 9 }, // ~288 seats (3-3-3)
                 new SeatingConfig { Id = 725, AircraftId = 242, SeatClass = SeatClass.Business, RowCount = 8, SeatsPerRow = 4 }, // ~30 seats (Newer Suite 1-2-1)
                 new SeatingConfig { Id = 726, AircraftId = 242, SeatClass = SeatClass.First, RowCount = 0, SeatsPerRow = 0 }, // ~0 seats (No First on 787)

                 // AircraftId = 243, AirlineId = 21, Model = "B748" (Qatar 747-8F)
                 new SeatingConfig { Id = 727, AircraftId = 243, SeatClass = SeatClass.Economy, RowCount = 32, SeatsPerRow = 8 }, // ~256 seats (Jump seats/crew rest)
                 new SeatingConfig { Id = 728, AircraftId = 243, SeatClass = SeatClass.Business, RowCount = 8, SeatsPerRow = 4 }, // ~32 seats (N/A)
                 new SeatingConfig { Id = 729, AircraftId = 243, SeatClass = SeatClass.First, RowCount = 2, SeatsPerRow = 4 } // ~8 seats (1-2-1 Suites)
            );
        }
    }
}