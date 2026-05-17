using Microsoft.EntityFrameworkCore;
using SIAirline.Models;

namespace SIAirline.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Aircraft> Aircrafts { get; set; }
        public DbSet<SeatingConfig> SeatingConfigs { get; set; }
        public DbSet<Destination> Destinations { get; set; }
        public DbSet<Flight> Flights { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Airline> Airlines { get; set; }
        public DbSet<Fares> Fares { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketContent> TicketContents { get; set; }
        public DbSet<Chat> Chats { get; set; }
        public DbSet<ChatContent> ChatContents { get; set; }
        public DbSet<Feedback> Feedback { get; set; }
        public DbSet<Loyalty> Loyalty { get; set; }
        public DbSet<LoyaltyTransaction> LoyaltyTransactions { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure the relationship between Aircraft and Airline
            modelBuilder.Entity<Aircraft>()
                .HasOne(a => a.Airline)            // Each Aircraft belongs to one Airline
                .WithMany(a => a.Aircraft)         // Each Airline can have many Aircraft
                .HasForeignKey(a => a.AirlineId)   // Foreign key in Aircraft
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete: if Airline is deleted, delete its Aircraft

            // Configure the one-to-one relationship between SeatingConfig and Aircraft
            modelBuilder.Entity<SeatingConfig>()
                .HasOne(sc => sc.Aircraft) // Each SeatingConfig belongs to one Aircraft
                .WithMany()               // Aircraft does not have a collection of SeatingConfigs
                .HasForeignKey(sc => sc.AircraftId) // Foreign key in SeatingConfig
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete: if Aircraft is deleted, delete its SeatingConfig

            // Relationship: Flight -> Aircraft (One-to-Many)
            modelBuilder.Entity<Flight>()
                .HasOne(f => f.Aircraft) // Each Flight belongs to one Aircraft
                .WithMany(a => a.Flights) // Each Aircraft can have many Flights
                .HasForeignKey(f => f.AircraftId) // Foreign key in Flight
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete: if Aircraft is deleted, delete its Flights

            // Relationship: Flight -> Destination (DepartureDestination, One-to-Many)
            modelBuilder.Entity<Flight>()
                .HasOne(f => f.DepartureDestination) // Each Flight has one DepartureDestination
                .WithMany(d => d.DepartureFlights) // Each Destination can be the departure for many Flights
                .HasForeignKey(f => f.DepartureDestinationId) // Foreign key in Flight
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete: if Destination is deleted, delete its DepartureFlights

            // Relationship: Flight -> Destination (ArrivalDestination, One-to-Many)
            modelBuilder.Entity<Flight>()
                .HasOne(f => f.ArrivalDestination) // Each Flight has one ArrivalDestination
                .WithMany(d => d.ArrivalFlights) // Each Destination can be the arrival for many Flights
                .HasForeignKey(f => f.ArrivalDestinationId) // Foreign key in Flight
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete: if Destination is deleted, delete its ArrivalFlights

            // Relationship: Flight -> Fares (One-to-Many)
            modelBuilder.Entity<Flight>()
                .HasOne(f => f.Fares) // Each Flight has one Fares
                .WithMany(fa => fa.Flights) // Each Fares can be used by many Flights
                .HasForeignKey(f => f.FaresId) // Foreign key in Flight
                .OnDelete(DeleteBehavior.NoAction); // If Fares is deleted, do nothing to its Flights

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Customer)              // Each Booking belongs to one Customer
                .WithMany(c => c.Bookings)            // Each Customer can have many Bookings
                .HasForeignKey(b => b.CustomerId)     // Foreign key in Booking
                .OnDelete(DeleteBehavior.Cascade);    // Cascade delete: if Customer is deleted, delete their Bookings

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Flight)              // Each Booking belongs to one Flight
                .WithMany(f => f.Bookings)          // Each Flight can have many Bookings
                .HasForeignKey(b => b.FlightId)     // Foreign key in Booking
                .OnDelete(DeleteBehavior.Cascade);  // Cascade delete: if Flight is deleted, delete the Bookings related to it

            // Configure the relationship between Customer and Ticket
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Customer)              // Each Ticket belongs to one Customer
                .WithMany(c => c.Tickets)             // Each Customer can have many Tickets
                .HasForeignKey(t => t.CustomerId)     // Foreign key in Ticket
                .OnDelete(DeleteBehavior.Cascade);    // Cascade delete: if Customer is deleted, delete their Tickets

            // Configure the relationship between Ticket and TicketContent
            modelBuilder.Entity<TicketContent>()
                .HasOne(tc => tc.Ticket)              // Each TicketContent belongs to one Ticket
                .WithMany(t => t.Contents)            // Each Ticket can have many TicketContents
                .HasForeignKey(tc => tc.TicketId)     // Foreign key in TicketContent
                .OnDelete(DeleteBehavior.Cascade);    // Cascade delete: if Ticket is deleted, delete its Contents

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Chat)               // Each Ticket has one Chat
                .WithOne(c => c.Ticket)            // Each Chat belongs to one Ticket
                                                   // The foreign key is in Chat, and it's also the unique identifier for the Chat related to the Ticket
                .HasForeignKey<Chat>(c => c.TicketId)
                .IsRequired() // Explicitly state the FK is required
                .OnDelete(DeleteBehavior.Cascade); // If a Ticket is deleted, delete its Chat

            // Relationship: Chat -> ChatContent (One-to-Many)
            modelBuilder.Entity<Chat>()
                .HasMany(c => c.Contents)          // Each Chat can have many ChatContents
                .WithOne(cc => cc.Chat)            // Each ChatContent belongs to one Chat
                .HasForeignKey(cc => cc.ChatId)    // Foreign key in ChatContent
                .IsRequired() // Explicitly state the FK is required
                .OnDelete(DeleteBehavior.Cascade); // If a Chat is deleted, delete its contents

            // Relationship: Customer -> Feedback (One-to-Many)
            modelBuilder.Entity<Customer>()
                .HasMany(c => c.FeedbackEntries)   // Each Customer can have many Feedback entries
                .WithOne(f => f.Customer)          // Each Feedback belongs to one Customer
                .HasForeignKey(f => f.CustomerId)  // Foreign key in Feedback
                .IsRequired() // Explicitly state the FK is required
                .OnDelete(DeleteBehavior.Cascade); // If a Customer is deleted, delete their Feedback entries

            // Relationship: Customer -> Loyalty (One-to-One)
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.Loyalty)             // Each Customer has one Loyalty
                .WithOne(l => l.Customer)           // Each Loyalty belongs to one Customer
                .HasForeignKey<Customer>(c => c.LoyaltyId) // Foreign key in Customer
                .IsRequired() // Explicitly state the FK is required
                .OnDelete(DeleteBehavior.Cascade);   // If a Customer is deleted, delete their Loyalty

            // Configure LoyaltyTransaction relationships
            modelBuilder.Entity<LoyaltyTransaction>()
                .HasOne(lt => lt.Customer)
                .WithMany(c => c.LoyaltyTransactions) // Add this navigation property
                .HasForeignKey(lt => lt.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LoyaltyTransaction>()
                .HasOne(lt => lt.Booking)
                .WithMany()
                .HasForeignKey(lt => lt.BookingId)
                .OnDelete(DeleteBehavior.SetNull);


            // Add dummy data
            AirlineDataSeeder.Seed(modelBuilder);
            DestinationDataSeeder.Seed(modelBuilder);
            AircraftDataSeeder.Seed(modelBuilder);
            SeatingConfDataSeeder.Seed(modelBuilder);
            UserDataSeeder.Seed(modelBuilder);
            CustomerDataSeeder.Seed(modelBuilder);
            FaresDataSeeder.Seed(modelBuilder);
            FlightDataSeeder.Seed(modelBuilder);
        }
    }
}