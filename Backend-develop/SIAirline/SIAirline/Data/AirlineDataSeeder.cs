using Microsoft.EntityFrameworkCore;
using SIAirline.Models;

namespace SIAirline.Data
{
    public static class AirlineDataSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Airline>().HasData(

                new Airline{Id=1, IATA="JU", ICAO="ASL", Name="Air Serbia"}, // Serbia

                new Airline{Id=2, IATA="OU", ICAO="CTN", Name="Croatia Airlines"}, // Croatia

                new Airline{Id=3, IATA="ZB", ICAO="ABN", Name="Air Albania"}, // Albania

                new Airline{Id=4, IATA="FB", ICAO="LZB", Name="Bulgaria Air"}, // Bulgaria

                new Airline{Id=5, IATA="RO", ICAO="ROT", Name="TAROM"}, // Romania

                new Airline{Id=6, IATA="A3", ICAO="AEE", Name="Aegean Airlines"}, // Greece

                new Airline{Id=7, IATA="ZQ", ICAO="MNE", Name="Air Montenegro"}, // Montenegro

                new Airline{Id=8, IATA="IN", ICAO="MAK", Name="MAT Macedonian Airlines"}, // North Macedonia 

                new Airline{Id=9, IATA="JA", ICAO="BON", Name="B&H Airlines"}, // Bosnia and Herzegovina 

                new Airline{Id=10, IATA="E5", ICAO="RGB", Name="Air Arabia Egypt"}, // Egypt 

                new Airline{Id=11, IATA="JP", ICAO="ADR", Name="Adria Airways"}, // Slovenia 

                new Airline{Id=12, IATA="TK", ICAO="THY", Name="Turkish Airlines"}, // Turkey

                new Airline{Id=13, IATA="AA", ICAO="AAL", Name="American Airlines"}, // USA

                new Airline{Id=14, IATA="DL", ICAO="DAL", Name="Delta Air Lines"}, // USA

                new Airline{Id=15, IATA="UA", ICAO="UAL", Name="United Airlines"}, // USA

                new Airline{Id=16, IATA="AF", ICAO="AFR", Name="Air France"}, // France

                new Airline{Id=17, IATA="LH", ICAO="DLH", Name="Lufthansa"}, // Germany

                new Airline{Id=18, IATA="BA", ICAO="BAW", Name="British Airways"}, // UK

                new Airline{Id=19, IATA="KL", ICAO="KLM", Name="KLM Royal Dutch Airlines"}, // Netherlands

                new Airline{Id=20, IATA="EK", ICAO="UAE", Name="Emirates"}, // UAE

                new Airline{Id=21, IATA="QR", ICAO="QTR", Name="Qatar Airways"}, // Qatar

                new Airline{Id=22, IATA="SQ", ICAO="SIA", Name="Singapore Airlines"}, // Singapore

                new Airline{Id=23, IATA="CX", ICAO="CPA", Name="Cathay Pacific"}, // Hong Kong SAR

                new Airline{Id=24, IATA="QF", ICAO="QFA", Name="Qantas"}, // Australia 

                new Airline{Id=25, IATA="NZ", ICAO="ANZ", Name="Air New Zealand"}, // New Zealand

                new Airline{Id=26, IATA="ET", ICAO="ETH", Name="Ethiopian Airlines"}, // Ethiopia

                new Airline{Id=27, IATA="JL", ICAO="JAL", Name="Japan Airlines"}, // Japan

                new Airline{Id=28, IATA="CA", ICAO="CCA", Name="Air China"}, // China

                new Airline{Id=29, IATA="AC", ICAO="ACA", Name="Air Canada"}, // Canada 

                new Airline{Id=30, IATA="FR", ICAO="RYR", Name="Ryanair"}, // Ireland

                new Airline{Id=31, IATA="U2", ICAO="EZY", Name="EasyJet"}, // UK

                new Airline{Id=32, IATA="LA", ICAO="LAN", Name="LATAM Airlines Group"}, // Chile/Brazil 

                new Airline{Id=33, IATA="VI", ICAO="VDA", Name="Volga-Dnepr Airlines"}, // Russia 

                new Airline{Id=34, IATA="4Y", ICAO="BGA", Name="Airbus Transport International"}, // France

                new Airline{Id=35, IATA="FX", ICAO="FDX", Name="FedEx Express"}, // USA

                new Airline{Id=36, IATA="5Y", ICAO="GTI", Name="Atlas Air"}, // USA 

                new Airline{Id=37, IATA="LY", ICAO="LYN", Name="Lynden Air Cargo"}, // USA

                new Airline{Id=38, IATA="KB", ICAO="KBA", Name="Kenn Borek Air"}, // Canada

                new Airline{Id=39, IATA="LM", ICAO="LOG", Name="Loganair"}, // UK

                new Airline{Id=40, IATA="7Z", ICAO="PHS", Name="PHI Aviation"}, // USA 

                new Airline{Id=41, IATA="NJ", ICAO="EJA", Name="NetJets"}, // USA

                new Airline{Id=42, IATA="NP", ICAO="NIA", Name="Nile Air"}, // Egypt

                new Airline{Id=43, IATA="SA", ICAO="SAA", Name="South African Airways"} // South Africa
            );
        }
    }
}