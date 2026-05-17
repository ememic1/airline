using Microsoft.EntityFrameworkCore;
using SIAirline.Models;

namespace SIAirline.Data
{
    public static class AircraftDataSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Aircraft>().HasData(
            new Aircraft { Id = 1, AirlineId = 7, Model = "F100", Description = "Fokker 100", RegistrationNumber = "U1AHI" },
            new Aircraft { Id = 2, AirlineId = 5, Model = "B461", Description = "BAe 146-100 Pax", RegistrationNumber = "06G4G" },
            new Aircraft { Id = 3, AirlineId = 5, Model = "B462", Description = "BAe 146-200 Pax", RegistrationNumber = "BWHB9" },
            new Aircraft { Id = 4, AirlineId = 5, Model = "B463", Description = "BAe 146-300 Pax", RegistrationNumber = "LSK4A" },
            new Aircraft { Id = 5, AirlineId = 19, Model = "E290", Description = "Embraer E190-E2", RegistrationNumber = "RJ1XI" },
            new Aircraft { Id = 6, AirlineId = 19, Model = "E295", Description = "Embraer E195-E2", RegistrationNumber = "BJ17I" },
            new Aircraft { Id = 7, AirlineId = 14, Model = "BCS1", Description = "Airbus A220-100", RegistrationNumber = "D9LSF" },
            new Aircraft { Id = 8, AirlineId = 14, Model = "BCS3", Description = "Airbus A220-200", RegistrationNumber = "4UXA8" },
            new Aircraft { Id = 9, AirlineId = 26, Model = "A310", Description = "Airbus A310 all pax models", RegistrationNumber = "4OH3H" },
            new Aircraft { Id = 10, AirlineId = 16, Model = "A318", Description = "Airbus A318", RegistrationNumber = "PQRTT" },
            new Aircraft { Id = 11, AirlineId = 3, Model = "A319", Description = "Airbus A319 Ceo", RegistrationNumber = "2PSGR" },
            new Aircraft { Id = 12, AirlineId = 6, Model = "A19N", Description = "Airbus A319 Neo", RegistrationNumber = "X9U9O" },
            new Aircraft { Id = 13, AirlineId = 1, Model = "A320", Description = "Airbus A320-100/200 Ceo", RegistrationNumber = "PZH4H" },
            new Aircraft { Id = 14, AirlineId = 13, Model = "A321", Description = "Airbus A321-100/200 Ceo", RegistrationNumber = "5X78C" },
            new Aircraft { Id = 15, AirlineId = 15, Model = "A21N", Description = "Airbus A321-200 Neo", RegistrationNumber = "CI4Y1" },
            new Aircraft { Id = 16, AirlineId = 24, Model = "A332", Description = "Airbus A330-200", RegistrationNumber = "IC6MD" },
            new Aircraft { Id = 17, AirlineId = 22, Model = "A333", Description = "Airbus A330-300", RegistrationNumber = "C1MPM" },
            new Aircraft { Id = 18, AirlineId = 23, Model = "A340", Description = "Airbus A340 all models", RegistrationNumber = "F3ZZ7" },
            new Aircraft { Id = 19, AirlineId = 2, Model = "A342", Description = "Airbus A340-200", RegistrationNumber = "0ZMN1" },  
            new Aircraft { Id = 20, AirlineId = 28, Model = "A343", Description = "Airbus A340-300", RegistrationNumber = "PBO3H" },  
            new Aircraft { Id = 21, AirlineId = 32, Model = "A345", Description = "Airbus A340-500", RegistrationNumber = "8ET51" },
            new Aircraft { Id = 22, AirlineId = 28, Model = "A346", Description = "Airbus A340-600", RegistrationNumber = "ZD7MF" },  
            new Aircraft { Id = 23, AirlineId = 12, Model = "A35K", Description = "Airbus A350-1000", RegistrationNumber = "RWD8S" },
            new Aircraft { Id = 24, AirlineId = 20, Model = "A388", Description = "Airbus A380 pax", RegistrationNumber = "321RL" },
            new Aircraft { Id = 25, AirlineId = 26, Model = "B703", Description = "Boeing 707-300 pax", RegistrationNumber = "G6W2W" },
            new Aircraft { Id = 26, AirlineId = 14, Model = "B712", Description = "Boeing 717", RegistrationNumber = "690AD" },
            new Aircraft { Id = 27, AirlineId = 15, Model = "B721", Description = "Boeing 727-100 pax", RegistrationNumber = "IVU83" },
            new Aircraft { Id = 28, AirlineId = 5, Model = "B722", Description = "Boeing 727-200 pax", RegistrationNumber = "IBGXR" },
            new Aircraft { Id = 29, AirlineId = 13, Model = "B731", Description = "Boeing 737-100 pax", RegistrationNumber = "JF78O" },
            new Aircraft { Id = 30, AirlineId = 13, Model = "B732", Description = "Boeing 737-200 pax", RegistrationNumber = "DDLC8" },
            new Aircraft { Id = 31, AirlineId = 1, Model = "B733", Description = "Boeing 737-300 pax", RegistrationNumber = "XZ796" },  
            new Aircraft { Id = 32, AirlineId = 18, Model = "B734", Description = "Boeing 737-400 pax", RegistrationNumber = "0X4CM" },
            new Aircraft { Id = 33, AirlineId = 15, Model = "B735", Description = "Boeing 737-500 pax", RegistrationNumber = "09T93" },
            new Aircraft { Id = 34, AirlineId = 6, Model = "B736", Description = "Boeing 737-600 pax", RegistrationNumber = "UC33M" },  
            new Aircraft { Id = 35, AirlineId = 12, Model = "B738", Description = "Boeing 737-800 pax", RegistrationNumber = "5UWJU" },
            new Aircraft { Id = 36, AirlineId = 12, Model = "B739", Description = "Boeing 737-900 pax", RegistrationNumber = "DOKAN" },  
            new Aircraft { Id = 37, AirlineId = 3, Model = "B737", Description = "Boeing 737-700 pax", RegistrationNumber = "SNL50" },  
            new Aircraft { Id = 38, AirlineId = 16, Model = "B741", Description = "Boeing 747-100 pax", RegistrationNumber = "ILMX0" },
            new Aircraft { Id = 39, AirlineId = 31, Model = "B742", Description = "Boeing 747-200 pax", RegistrationNumber = "XNYLZ" },  
            new Aircraft { Id = 40, AirlineId = 3, Model = "B743", Description = "Boeing 747-300 pax", RegistrationNumber = "DDJSI" },  
            new Aircraft { Id = 41, AirlineId = 16, Model = "B744", Description = "Boeing 747-400 pax", RegistrationNumber = "TRXC8" },
            new Aircraft { Id = 42, AirlineId = 22, Model = "B748", Description = "Boeing 747-8 pax", RegistrationNumber = "J67SY" },
            new Aircraft { Id = 43, AirlineId = 24, Model = "N74S", Description = "Boeing 747SP", RegistrationNumber = "C663X" },
            new Aircraft { Id = 44, AirlineId = 24, Model = "B74R", Description = "Boeing 747SR pax", RegistrationNumber = "TCW9A" },
            new Aircraft { Id = 45, AirlineId = 13, Model = "B752", Description = "Boeing 757-200 pax", RegistrationNumber = "TVCGT" },
            new Aircraft { Id = 46, AirlineId = 12, Model = "B753", Description = "Boeing 757-300 pax", RegistrationNumber = "WH5G1" },  
            new Aircraft { Id = 47, AirlineId = 15, Model = "B762", Description = "Boeing 767-200 pax", RegistrationNumber = "HQ7CF" },
            new Aircraft { Id = 48, AirlineId = 15, Model = "B763", Description = "Boeing 767-300 pax", RegistrationNumber = "08IWQ" },
            new Aircraft { Id = 49, AirlineId = 35, Model = "B764", Description = "Boeing 767-400 pax", RegistrationNumber = "UR29H" },
            new Aircraft { Id = 50, AirlineId = 22, Model = "B772", Description = "Boeing 777-200 pax", RegistrationNumber = "3LTT2" },  
            new Aircraft { Id = 51, AirlineId = 23, Model = "B773", Description = "Boeing 777-300 pax", RegistrationNumber = "0XGX7" },  
            new Aircraft { Id = 52, AirlineId = 17, Model = "B77W", Description = "Boeing 777-300ER pax", RegistrationNumber = "687BP" },
            new Aircraft { Id = 53, AirlineId = 26, Model = "B78X", Description = "Boeing 787-10 pax", RegistrationNumber = "BJD0P" },  
            new Aircraft { Id = 54, AirlineId = 43, Model = "B788", Description = "Boeing 787-8 pax", RegistrationNumber = "0NIII" },  
            new Aircraft { Id = 55, AirlineId = 17, Model = "B789", Description = "Boeing 787-9 pax", RegistrationNumber = "ML69X" },
            new Aircraft { Id = 56, AirlineId = 13, Model = "B37M", Description = "Boeing 737 MAX 7 pax", RegistrationNumber = "HMJSN" },
            new Aircraft { Id = 57, AirlineId = 30, Model = "B38M", Description = "Boeing 737 MAX 8 pax", RegistrationNumber = "JAY7T" },
            new Aircraft { Id = 58, AirlineId = 15, Model = "B39M", Description = "Boeing 737 MAX 9 pax", RegistrationNumber = "M80EA" },
            new Aircraft { Id = 59, AirlineId = 33, Model = "AN22", Description = "Antonov AN-22", RegistrationNumber = "VOL0V" },
            new Aircraft { Id = 60, AirlineId = 33, Model = "AN26", Description = "Antonov AN-26", RegistrationNumber = "YBLHY" },
            new Aircraft { Id = 61, AirlineId = 38, Model = "AN28", Description = "Antonov AN-28 / PZL Miele M-28 Skytruck", RegistrationNumber = "WC8EW" },  
            new Aircraft { Id = 62, AirlineId = 42, Model = "AN30", Description = "Antonov AN-30", RegistrationNumber = "C2VPB" },
            new Aircraft { Id = 63, AirlineId = 33, Model = "AN32", Description = "Antonov AN-32", RegistrationNumber = "VOI7K" },
            new Aircraft { Id = 64, AirlineId = 38, Model = "AN38", Description = "Antonov AN-38", RegistrationNumber = "UDRZS" },
            new Aircraft { Id = 65, AirlineId = 4, Model = "A148", Description = "Antonov AN-148-100", RegistrationNumber = "4BPEK" },
            new Aircraft { Id = 66, AirlineId = 23, Model = "A30B", Description = "Airbus Industrie A300 pax", RegistrationNumber = "AN8BG" },  
            new Aircraft { Id = 67, AirlineId = 17, Model = "A306", Description = "Airbus Industrie A300-600 pax", RegistrationNumber = "NLD8K" },
            new Aircraft { Id = 68, AirlineId = 34, Model = "A3ST", Description = "Airbus Industrie A300-600ST Beluga Freighter", RegistrationNumber = "SQ4WF" },
            new Aircraft { Id = 69, AirlineId = 21, Model = "AC68", Description = "Gulfstream/Rockwell (Aero) Commander", RegistrationNumber = "W9RZ4" },
            new Aircraft { Id = 70, AirlineId = 18, Model = "AC90", Description = "Gulfstream/Rockwell (Aero) Turbo Commander", RegistrationNumber = "UAVJZ" },
            new Aircraft { Id = 71, AirlineId = 18, Model = "AN24", Description = "Antonov AN-24", RegistrationNumber = "4HE9O" },  
            new Aircraft { Id = 72, AirlineId = 21, Model = "AN72", Description = "Antonov AN-72 / AN-74", RegistrationNumber = "N6JWN" },  
            new Aircraft { Id = 73, AirlineId = 26, Model = "AN12", Description = "Antonov AN-12", RegistrationNumber = "JODKQ" },  
            new Aircraft { Id = 74, AirlineId = 29, Model = "RJ1H", Description = "Avro RJ100 Avroliner", RegistrationNumber = "DFF3W" },  
            new Aircraft { Id = 75, AirlineId = 29, Model = "RJ70", Description = "Avro RJ70 Avroliner", RegistrationNumber = "X6MYK" },
            new Aircraft { Id = 76, AirlineId = 29, Model = "RJ85", Description = "Avro RJ85 Avroliner", RegistrationNumber = "1NB0G" },
            new Aircraft { Id = 77, AirlineId = 5, Model = "AT43", Description = "Aerospatiale/Alenia ATR 42-300 / 320", RegistrationNumber = "SW43H" },
            new Aircraft { Id = 78, AirlineId = 5, Model = "AT45", Description = "Aerospatiale/Alenia ATR 42-500", RegistrationNumber = "YOWMP" },
            new Aircraft { Id = 79, AirlineId = 1, Model = "AT72", Description = "Aerospatiale/Alenia ATR 72", RegistrationNumber = "0J04P" },
            new Aircraft { Id = 80, AirlineId = 29, Model = "RX1H", Description = "Avro RJX100", RegistrationNumber = "K0APC" },
            new Aircraft { Id = 81, AirlineId = 29, Model = "RX85", Description = "Avro RJX85", RegistrationNumber = "MW7RU" },
            new Aircraft { Id = 82, AirlineId = 5, Model = "BA11", Description = "British Aerospace (BAC) One Eleven / RomBAC One Eleven", RegistrationNumber = "UKU0I" },
            new Aircraft { Id = 83, AirlineId = 27, Model = "B720", Description = "Boeing 720B pax", RegistrationNumber = "5ARF9" },
            new Aircraft { Id = 84, AirlineId = 38, Model = "B190", Description = "Beechcraft 1900/1900C/1900D", RegistrationNumber = "N1ATR" },
            new Aircraft { Id = 85, AirlineId = 39, Model = "BN2P", Description = "Pilatus Britten-Norman BN-2A/B Islander", RegistrationNumber = "SKWMO" },  
            new Aircraft { Id = 86, AirlineId = 39, Model = "TRIS", Description = "Pilatus Britten-Norman BN-2A Mk III Trislander", RegistrationNumber = "UP7RJ" },
            new Aircraft { Id = 87, AirlineId = 28, Model = "AJ27", Description = "COMAC ARJ21", RegistrationNumber = "R6JJI" },
            new Aircraft { Id = 88, AirlineId = 9, Model = "CL60", Description = "Canadair Challenger", RegistrationNumber = "4WZ1P" },
            new Aircraft { Id = 89, AirlineId = 9, Model = "GLEX", Description = "Canadair Global Express", RegistrationNumber = "GL4CU" },
            new Aircraft { Id = 90, AirlineId = 39, Model = "NOMA", Description = "Government Aircraft Factories N22B / N24A Nomad", RegistrationNumber = "FQX27" },
            new Aircraft { Id = 91, AirlineId = 9, Model = "CL44", Description = "Canadair CL-44", RegistrationNumber = "AIX5W" },
            new Aircraft { Id = 92, AirlineId = 41, Model = "C750", Description = "Cessna 750 Citation X", RegistrationNumber = "KUETU" },
            new Aircraft { Id = 93, AirlineId = 11, Model = "CRJ1", Description = "Canadair Regional Jet 100", RegistrationNumber = "4AZ3S" },
            new Aircraft { Id = 94, AirlineId = 17, Model = "CRJ2", Description = "Canadair Regional Jet 200", RegistrationNumber = "CAIDQ" },  
            new Aircraft { Id = 95, AirlineId = 2, Model = "CRJ7", Description = "Canadair Regional Jet 700", RegistrationNumber = "6FYGN" },  
            new Aircraft { Id = 96, AirlineId = 11, Model = "CRJ9", Description = "Canadair Regional Jet 900", RegistrationNumber = "L6QAZ" },
            new Aircraft { Id = 97, AirlineId = 7, Model = "CRJX", Description = "Canadair Regional Jet 1000", RegistrationNumber = "QACM4" },  
            new Aircraft { Id = 98, AirlineId = 16, Model = "S210", Description = "Aerospatiale (Sud Aviation) Se.210 Caravelle", RegistrationNumber = "2W0WY" },
            new Aircraft { Id = 99, AirlineId = 10, Model = "C212", Description = "CASA / IPTN 212 Aviocar", RegistrationNumber = "RFRCW" },
            new Aircraft { Id = 100, AirlineId = 7, Model = "CN35", Description = "CASA / IPTN CN-235", RegistrationNumber = "3Y8CS" },
            new Aircraft { Id = 101, AirlineId = 7, Model = "CVLP", Description = "Convair CV-240 pax", RegistrationNumber = "0INF0" },
            new Aircraft { Id = 102, AirlineId = 36, Model = "CVLT", Description = "Convair CV-580 pax", RegistrationNumber = "VI9TY" },
            new Aircraft { Id = 103, AirlineId = 13, Model = "DC10", Description = "Douglas DC-10 pax", RegistrationNumber = "FOC56" },  
            new Aircraft { Id = 104, AirlineId = 30, Model = "D228", Description = "Fairchild Dornier Do.228", RegistrationNumber = "17B94" },
            new Aircraft { Id = 105, AirlineId = 31, Model = "D328", Description = "Fairchild Dornier Do.328", RegistrationNumber = "RA6RO" },
            new Aircraft { Id = 106, AirlineId = 35, Model = "DC85", Description = "Douglas DC-8-50 Freighter", RegistrationNumber = "N5MU3" },  
            new Aircraft { Id = 107, AirlineId = 14, Model = "DC91", Description = "Douglas DC-9-10 pax", RegistrationNumber = "9M1Q9" },  
            new Aircraft { Id = 108, AirlineId = 32, Model = "DC3", Description = "Douglas DC-3 pax", RegistrationNumber = "BKJ74" },
            new Aircraft { Id = 109, AirlineId = 32, Model = "DC4", Description = "Douglas DC-4 pax", RegistrationNumber = "G4AOF" },
            new Aircraft { Id = 110, AirlineId = 32, Model = "DC6", Description = "Douglas DC6A/B pax", RegistrationNumber = "XK23C" },
            new Aircraft { Id = 111, AirlineId = 25, Model = "DH8A", Description = "De Havilland Canada DHC-8-100 Dash 8 / 8Q", RegistrationNumber = "RQNZQ" },
            new Aircraft { Id = 112, AirlineId = 25, Model = "DH8B", Description = "De Havilland Canada DHC-8-200 Dash 8 / 8Q", RegistrationNumber = "6ENJR" },
            new Aircraft { Id = 113, AirlineId = 2, Model = "DH8C", Description = "De Havilland Canada DHC-8-300 Dash 8 / 8Q", RegistrationNumber = "CVTIT" },
            new Aircraft { Id = 114, AirlineId = 2, Model = "DH8D", Description = "De Havilland Canada DHC-8-400 Dash 8Q", RegistrationNumber = "4C4SL" },
            new Aircraft { Id = 115, AirlineId = 24, Model = "DHC7", Description = "De Havilland Canada DHC-7 Dash 7", RegistrationNumber = "BK9ZQ" },
            new Aircraft { Id = 116, AirlineId = 24, Model = "DHC4", Description = "De Havilland Canada DHC-4 Caribou", RegistrationNumber = "I8JLH" },
            new Aircraft { Id = 117, AirlineId = 39, Model = "DOVE", Description = "De Havilland DH.104 Dove", RegistrationNumber = "5U0PS" },  
            new Aircraft { Id = 118, AirlineId = 27, Model = "HERN", Description = "De Havilland DH.114 Heron", RegistrationNumber = "U4ODI" },  
            new Aircraft { Id = 119, AirlineId = 29, Model = "DHC3", Description = "De Havilland Canada DHC-3 Turbo Otter", RegistrationNumber = "LPSIV" },
            new Aircraft { Id = 120, AirlineId = 27, Model = "DHC2", Description = "De Havilland Canada DHC-2 Beaver", RegistrationNumber = "KJFEC" },  
            new Aircraft { Id = 121, AirlineId = 18, Model = "DH2T", Description = "De Havilland Canada DHC-2 Turbo-Beaver", RegistrationNumber = "N2DVC" },
            new Aircraft { Id = 122, AirlineId = 29, Model = "DHC6", Description = "De Havilland Canada DHC-6 Twin Otter", RegistrationNumber = "K78EH" },
            new Aircraft { Id = 123, AirlineId = 19, Model = "E170", Description = "Embraer 170", RegistrationNumber = "1I0GJ" },
            new Aircraft { Id = 124, AirlineId = 4, Model = "E190", Description = "Embraer 190", RegistrationNumber = "EIQKK" },
            new Aircraft { Id = 125, AirlineId = 40, Model = "EC30", Description = "Eurocopter EC.130", RegistrationNumber = "IYDEB" },
            new Aircraft { Id = 126, AirlineId = 19, Model = "E75S", Description = "Embraer 175 (Short wing)", RegistrationNumber = "N7CGN" },
            new Aircraft { Id = 127, AirlineId = 19, Model = "E75L", Description = "Embraer 175 (Long Wing)", RegistrationNumber = "B0ADU" },
            new Aircraft { Id = 128, AirlineId = 19, Model = "E195", Description = "Embraer 195", RegistrationNumber = "OXK5W" },
            new Aircraft { Id = 129, AirlineId = 19, Model = "E120", Description = "Embraer EMB.120 Brasilia", RegistrationNumber = "MEHZ4" },
            new Aircraft { Id = 130, AirlineId = 24, Model = "E110", Description = "Embraer EMB.110 Bandeirnate", RegistrationNumber = "LZPTL" },  
            new Aircraft { Id = 131, AirlineId = 19, Model = "E135", Description = "Embraer RJ135", RegistrationNumber = "CJAOQ" },
            new Aircraft { Id = 132, AirlineId = 41, Model = "E35L", Description = "Embraer Legacy 600 / Legacy 650", RegistrationNumber = "BJK9H" },
            new Aircraft { Id = 133, AirlineId = 13, Model = "E145", Description = "Embraer RJ145 Amazon", RegistrationNumber = "B1AOC" },  
            new Aircraft { Id = 134, AirlineId = 7, Model = "F28", Description = "Fokker F.28 Fellowship 1000", RegistrationNumber = "W4H0Z" },
            new Aircraft { Id = 135, AirlineId = 24, Model = "F27", Description = "Fokker F.27 Friendship / Fairchild F.27", RegistrationNumber = "FJNV4" },
            new Aircraft { Id = 136, AirlineId = 15, Model = "F50", Description = "Fokker 50", RegistrationNumber = "DHWL0" },
            new Aircraft { Id = 137, AirlineId = 19, Model = "F70", Description = "Fokker 70", RegistrationNumber = "2RRLH" },
            new Aircraft { Id = 138, AirlineId = 36, Model = "FH227", Description = "Fairchild FH.227", RegistrationNumber = "JQ0VV" },
            new Aircraft { Id = 139, AirlineId = 26, Model = "J328", Description = "Fairchild Dornier 328JET", RegistrationNumber = "XXO70" },  
            new Aircraft { Id = 140, AirlineId = 21, Model = "G73T", Description = "Grumman G.73 Turbo Mallard", RegistrationNumber = "8O7DA" },
            new Aircraft { Id = 141, AirlineId = 21, Model = "G159", Description = "Gulfstream Aerospace G-159 Gulfstream I", RegistrationNumber = "OYJ0Q" },
            new Aircraft { Id = 142, AirlineId = 39, Model = "COUC", Description = "Helio H-250 Courier / H-295 / 385 Super Courier", RegistrationNumber = "3CEFU" },
            new Aircraft { Id = 143, AirlineId = 1, Model = "A748", Description = "Hawker Siddeley HS.748", RegistrationNumber = "GXL6S" },
            new Aircraft { Id = 144, AirlineId = 8, Model = "I114", Description = "Ilyushin IL114", RegistrationNumber = "6OX0S" },
            new Aircraft { Id = 145, AirlineId = 17, Model = "IL96", Description = "Ilyushin IL96-300 pax", RegistrationNumber = "19H36" },
            new Aircraft { Id = 146, AirlineId = 23, Model = "IL62", Description = "Ilyushin IL62", RegistrationNumber = "Z3Y5C" },  
            new Aircraft { Id = 147, AirlineId = 20, Model = "IL76", Description = "Ilyushin IL76", RegistrationNumber = "P7V5U" },  
            new Aircraft { Id = 148, AirlineId = 1, Model = "IL18", Description = "Ilyushin IL18", RegistrationNumber = "H6RNB" },
            new Aircraft { Id = 149, AirlineId = 18, Model = "JS31", Description = "British Aerospace Jetstream 31", RegistrationNumber = "Z2P7S" },
            new Aircraft { Id = 150, AirlineId = 18, Model = "JS32", Description = "British Aerospace Jetstream 32", RegistrationNumber = "8M3WU" },
            new Aircraft { Id = 151, AirlineId = 12, Model = "JS41", Description = "British Aerospace Jetstream 41", RegistrationNumber = "GMJBO" },
            new Aircraft { Id = 152, AirlineId = 17, Model = "JU52", Description = "Junkers Ju52/3M", RegistrationNumber = "3ZMJN" },
            new Aircraft { Id = 153, AirlineId = 14, Model = "L101", Description = "Lockheed L-1011 Tristar pax", RegistrationNumber = "83SUV" },
            new Aircraft { Id = 154, AirlineId = 12, Model = "CONI", Description = "Lockheed L-1049 Super Constellation", RegistrationNumber = "46BIA" },
            new Aircraft { Id = 155, AirlineId = 10, Model = "L410", Description = "LET 410", RegistrationNumber = "U1NOX" },  
            new Aircraft { Id = 156, AirlineId = 12, Model = "L188", Description = "Lockheed L-188 Electra pax", RegistrationNumber = "B8EU7" },
            new Aircraft { Id = 157, AirlineId = 37, Model = "C130", Description = "Lockheed L-182 / 282 / 382 (L-100) Hercules", RegistrationNumber = "0YCPZ" },  
            new Aircraft { Id = 158, AirlineId = 15, Model = "MD11", Description = "McDonnell Douglas MD11 pax", RegistrationNumber = "3SSEP" },
            new Aircraft { Id = 159, AirlineId = 22, Model = "MD80", Description = "McDonnell Douglas MD80", RegistrationNumber = "MN2OU" },  
            new Aircraft { Id = 160, AirlineId = 40, Model = "B105", Description = "Eurocopter (MBB) Bo.105", RegistrationNumber = "WJE53" },  
            new Aircraft { Id = 161, AirlineId = 40, Model = "EXPL", Description = "MD Helicopters MD900 Explorer", RegistrationNumber = "FJWJD" },
            new Aircraft { Id = 162, AirlineId = 27, Model = "MI8", Description = "MIL Mi-8 / Mi-17 / Mi-171 / Mil-172", RegistrationNumber = "OD0L2" },  
            new Aircraft { Id = 163, AirlineId = 43, Model = "MU2", Description = "Mitsubishi Mu-2", RegistrationNumber = "JCR1T" },  
            new Aircraft { Id = 164, AirlineId = 16, Model = "ND2", Description = "Aerospatiale (Nord) 262", RegistrationNumber = "JMCI7" },
            new Aircraft { Id = 165, AirlineId = 16, Model = "NDC", Description = "Aerospatiale SN.601 Corvette", RegistrationNumber = "RMHIT" },
            new Aircraft { Id = 166, AirlineId = 15, Model = "A20N", Description = "Airbus A320-200 Neo", RegistrationNumber = "BOFSG" },  
            new Aircraft { Id = 167, AirlineId = 12, Model = "A330", Description = "Airbus A330 all models", RegistrationNumber = "MLDAN" },
            new Aircraft { Id = 168, AirlineId = 14, Model = "A338", Description = "Airbus A330-800 Neo", RegistrationNumber = "69GKA" },  
            new Aircraft { Id = 169, AirlineId = 6, Model = "A339", Description = "Airbus A330-900 Neo", RegistrationNumber = "BZSWT" },
            new Aircraft { Id = 170, AirlineId = 12, Model = "A359", Description = "Airbus A350-900", RegistrationNumber = "UYMLK" },
            new Aircraft { Id = 171, AirlineId = 33, Model = "A140", Description = "Antonov AN-140", RegistrationNumber = "RAJPS" },
            new Aircraft { Id = 172, AirlineId = 33, Model = "A124", Description = "Antonov AN-124 Ruslan", RegistrationNumber = "96S7Q" },
            new Aircraft { Id = 173, AirlineId = 33, Model = "A225", Description = "Antonov AN-225", RegistrationNumber = "IKTZZ" },
            //New aircrafts added to the list, same models as above but different airline
            new Aircraft { Id = 174, AirlineId = 31, Model = "A20N", Description = "Airbus A320-200 Neo", RegistrationNumber = "GUZHA" }, // EasyJet
                new Aircraft { Id = 175, AirlineId = 6, Model = "A20N", Description = "Airbus A320-200 Neo", RegistrationNumber = "SXNEO" }, // Aegean
                new Aircraft { Id = 176, AirlineId = 17, Model = "A320", Description = "Airbus A320-100/200 Ceo", RegistrationNumber = "DAIUQ" }, // Lufthansa
                new Aircraft { Id = 177, AirlineId = 1, Model = "A320", Description = "Airbus A320-100/200 Ceo", RegistrationNumber = "YUAPO" }, // Air Serbia
                new Aircraft { Id = 178, AirlineId = 13, Model = "A319", Description = "Airbus A319 Ceo", RegistrationNumber = "N742PS" }, // American Airlines
                new Aircraft { Id = 179, AirlineId = 15, Model = "A319", Description = "Airbus A319 Ceo", RegistrationNumber = "N839UA" }, // United Airlines
                new Aircraft { Id = 180, AirlineId = 12, Model = "A21N", Description = "Airbus A321-200 Neo", RegistrationNumber = "TCLSN" }, // Turkish Airlines
                new Aircraft { Id = 181, AirlineId = 14, Model = "A321", Description = "Airbus A321-100/200 Ceo", RegistrationNumber = "N301DN" }, // Delta Air Lines
                new Aircraft { Id = 182, AirlineId = 18, Model = "A320", Description = "Airbus A320-100/200 Ceo", RegistrationNumber = "GEUYP" }, // British Airways
                new Aircraft { Id = 183, AirlineId = 29, Model = "A319", Description = "Airbus A319 Ceo", RegistrationNumber = "CFYIY" }, // Air Canada
                new Aircraft { Id = 184, AirlineId = 30, Model = "B738", Description = "Boeing 737-800 pax", RegistrationNumber = "EIDHW" }, // Ryanair
                new Aircraft { Id = 185, AirlineId = 13, Model = "B738", Description = "Boeing 737-800 pax", RegistrationNumber = "N917NN" }, // American Airlines
                new Aircraft { Id = 186, AirlineId = 15, Model = "B738", Description = "Boeing 737-800 pax", RegistrationNumber = "N76518" }, // United Airlines
                new Aircraft { Id = 187, AirlineId = 19, Model = "B38M", Description = "Boeing 737 MAX 8 pax", RegistrationNumber = "PHBCA" }, // KLM 
                new Aircraft { Id = 188, AirlineId = 12, Model = "B38M", Description = "Boeing 737 MAX 8 pax", RegistrationNumber = "TCLCO" }, // Turkish Airlines
                new Aircraft { Id = 189, AirlineId = 14, Model = "B737", Description = "Boeing 737-700 pax", RegistrationNumber = "N303DQ" }, // Delta Air Lines
                new Aircraft { Id = 190, AirlineId = 15, Model = "B739", Description = "Boeing 737-900 pax", RegistrationNumber = "N62895" }, // United Airlines
                new Aircraft { Id = 191, AirlineId = 29, Model = "B39M", Description = "Boeing 737 MAX 9 pax", RegistrationNumber = "CFSMS" }, // Air Canada
                new Aircraft { Id = 192, AirlineId = 24, Model = "B738", Description = "Boeing 737-800 pax", RegistrationNumber = "VHVXM" }, // Qantas
                new Aircraft { Id = 193, AirlineId = 26, Model = "B38M", Description = "Boeing 737 MAX 8 pax", RegistrationNumber = "ETAVM" }, // Ethiopian Airlines
                new Aircraft { Id = 194, AirlineId = 30, Model = "B738", Description = "Boeing 737-800 pax", RegistrationNumber = "EIEBE" }, // Ryanair
                new Aircraft { Id = 195, AirlineId = 30, Model = "B738", Description = "Boeing 737-800 pax", RegistrationNumber = "EIFRO" }, // Ryanair
                new Aircraft { Id = 196, AirlineId = 30, Model = "B38M", Description = "Boeing 737 MAX 8 200", RegistrationNumber = "EIHAT" }, // Ryanair
                new Aircraft { Id = 197, AirlineId = 31, Model = "A319", Description = "Airbus A319 Ceo", RegistrationNumber = "GEZGA" }, // EasyJet
                new Aircraft { Id = 198, AirlineId = 31, Model = "A320", Description = "Airbus A320-100/200 Ceo", RegistrationNumber = "GEZUA" }, // EasyJet
                new Aircraft { Id = 199, AirlineId = 31, Model = "A21N", Description = "Airbus A321-200 Neo", RegistrationNumber = "GUZMA" }, // EasyJet
                new Aircraft { Id = 200, AirlineId = 13, Model = "A320", Description = "Airbus A320-100/200 Ceo", RegistrationNumber = "N106US" }, // American Airlines
                new Aircraft { Id = 201, AirlineId = 13, Model = "A321", Description = "Airbus A321-100/200 Ceo", RegistrationNumber = "N162AA" }, // American Airlines
                new Aircraft { Id = 202, AirlineId = 13, Model = "A21N", Description = "Airbus A321-200 Neo", RegistrationNumber = "N400AN" }, // American Airlines
                new Aircraft { Id = 203, AirlineId = 14, Model = "A320", Description = "Airbus A320-100/200 Ceo", RegistrationNumber = "N373NW" }, // Delta Air Lines
                new Aircraft { Id = 204, AirlineId = 14, Model = "A20N", Description = "Airbus A320-200 Neo", RegistrationNumber = "N501DZ" }, // Delta Air Lines
                new Aircraft { Id = 205, AirlineId = 14, Model = "B738", Description = "Boeing 737-800 pax", RegistrationNumber = "N3746H" }, // Delta Air Lines
                new Aircraft { Id = 206, AirlineId = 15, Model = "B737", Description = "Boeing 737-700 pax", RegistrationNumber = "N14735" }, // United Airlines
                new Aircraft { Id = 207, AirlineId = 15, Model = "A320", Description = "Airbus A320-100/200 Ceo", RegistrationNumber = "N475UA" }, // United Airlines
                new Aircraft { Id = 208, AirlineId = 15, Model = "B38M", Description = "Boeing 737 MAX 8 pax", RegistrationNumber = "N27503" }, // United Airlines
                new Aircraft { Id = 209, AirlineId = 12, Model = "B738", Description = "Boeing 737-800 pax", RegistrationNumber = "TCJHL" }, // Turkish Airlines
                new Aircraft { Id = 210, AirlineId = 12, Model = "A320", Description = "Airbus A320-100/200 Ceo", RegistrationNumber = "TCJPR" }, // Turkish Airlines
                new Aircraft { Id = 211, AirlineId = 12, Model = "A321", Description = "Airbus A321-100/200 Ceo", RegistrationNumber = "TCJSL" }, // Turkish Airlines
                new Aircraft { Id = 212, AirlineId = 17, Model = "A319", Description = "Airbus A319 Ceo", RegistrationNumber = "DAILU" }, // Lufthansa
                new Aircraft { Id = 213, AirlineId = 17, Model = "A20N", Description = "Airbus A320-200 Neo", RegistrationNumber = "DAINC" }, // Lufthansa
                new Aircraft { Id = 214, AirlineId = 17, Model = "A21N", Description = "Airbus A321-200 Neo", RegistrationNumber = "DAIED" }, // Lufthansa
                new Aircraft { Id = 215, AirlineId = 16, Model = "A319", Description = "Airbus A319 Ceo", RegistrationNumber = "FGRXG" }, // Air France
                new Aircraft { Id = 216, AirlineId = 16, Model = "A320", Description = "Airbus A320-100/200 Ceo", RegistrationNumber = "FGKXP" }, // Air France
                new Aircraft { Id = 217, AirlineId = 16, Model = "A321", Description = "Airbus A321-100/200 Ceo", RegistrationNumber = "FGTAT" }, // Air France
                new Aircraft { Id = 218, AirlineId = 18, Model = "A319", Description = "Airbus A319 Ceo", RegistrationNumber = "GEUPJ" }, // British Airways
                new Aircraft { Id = 219, AirlineId = 18, Model = "A20N", Description = "Airbus A320-200 Neo", RegistrationNumber = "GTTNA" }, // British Airways
                new Aircraft { Id = 220, AirlineId = 18, Model = "A21N", Description = "Airbus A321-200 Neo", RegistrationNumber = "GNEOR" }, // British Airways
                new Aircraft { Id = 221, AirlineId = 19, Model = "B737", Description = "Boeing 737-700 pax", RegistrationNumber = "PHBGT" }, // KLM
                new Aircraft { Id = 222, AirlineId = 19, Model = "B738", Description = "Boeing 737-800 pax", RegistrationNumber = "PHBXY" }, // KLM
                new Aircraft { Id = 223, AirlineId = 19, Model = "B739", Description = "Boeing 737-900 pax", RegistrationNumber = "PHBXS" }, // KLM
                new Aircraft { Id = 224, AirlineId = 6, Model = "A320", Description = "Airbus A320-100/200 Ceo", RegistrationNumber = "SXDGY" }, // Aegean
                new Aircraft { Id = 225, AirlineId = 6, Model = "A321", Description = "Airbus A321-100/200 Ceo", RegistrationNumber = "SXDVZ" }, // Aegean
                new Aircraft { Id = 226, AirlineId = 28, Model = "B738", Description = "Boeing 737-800 pax", RegistrationNumber = "B5497" }, // Air China
                new Aircraft { Id = 227, AirlineId = 28, Model = "A319", Description = "Airbus A319 Ceo", RegistrationNumber = "B6185" }, // Air China
                new Aircraft { Id = 228, AirlineId = 28, Model = "A321", Description = "Airbus A321-100/200 Ceo", RegistrationNumber = "B1880" }, // Air China
                new Aircraft { Id = 229, AirlineId = 29, Model = "B738", Description = "Boeing 737 MAX 8 pax", RegistrationNumber = "CFSNQ" }, // Air Canada
                new Aircraft { Id = 230, AirlineId = 29, Model = "A321", Description = "Airbus A321-100/200 Ceo", RegistrationNumber = "CGITU" }, // Air Canada
                new Aircraft { Id = 231, AirlineId = 10, Model = "A320", Description = "Airbus A320-100/200 Ceo", RegistrationNumber = "SUNMA" }, // Air Arabia Egypt
                new Aircraft { Id = 232, AirlineId = 42, Model = "A320", Description = "Airbus A320-100/200 Ceo", RegistrationNumber = "SUNPD" }, // Nile Air
                new Aircraft { Id = 233, AirlineId = 43, Model = "A319", Description = "Airbus A319 Ceo", RegistrationNumber = "ZSSFJ" }, // South African Airways
                new Aircraft { Id = 234, AirlineId = 20, Model = "A388", Description = "Airbus A380 pax", RegistrationNumber = "A6-EOM" },
                new Aircraft { Id = 235, AirlineId = 20, Model = "A388", Description = "Airbus A380 pax", RegistrationNumber = "A6-EVS" },
                new Aircraft { Id = 236, AirlineId = 20, Model = "B77W", Description = "Boeing 777-300ER pax", RegistrationNumber = "A6-EQH" },
                new Aircraft { Id = 237, AirlineId = 20, Model = "B77W", Description = "Boeing 777-300ER pax", RegistrationNumber = "A6-ENV" },
                new Aircraft { Id = 238, AirlineId = 20, Model = "B772", Description = "Boeing 777-200LR pax", RegistrationNumber = "A6-EWI" }, 
                new Aircraft { Id = 239, AirlineId = 21, Model = "A35K", Description = "Airbus A350-1000", RegistrationNumber = "A7-ANB" },
                new Aircraft { Id = 240, AirlineId = 21, Model = "A359", Description = "Airbus A350-900", RegistrationNumber = "A7-ALZ" },
                new Aircraft { Id = 241, AirlineId = 21, Model = "B77W", Description = "Boeing 777-300ER pax", RegistrationNumber = "A7-BEV" },
                new Aircraft { Id = 242, AirlineId = 21, Model = "B789", Description = "Boeing 787-9 pax", RegistrationNumber = "A7-BHN" },
                new Aircraft { Id = 243, AirlineId = 21, Model = "B748", Description = "Boeing 747-8F", RegistrationNumber = "A7-BGB" } 
            );
        }
    }
}
