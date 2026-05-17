public class BookingDto
{
    public int Id { get; set; }
    public string SeatNumber { get; set; }
    public string SeatClass { get; set; }
    public DateTime BookingTime { get; set; }
    public string Status { get; set; }
    public string? ExtraReservations { get; set; }

    public int FlightId { get; set; }
    public int CustomerId { get; set; }
}

public class BookingCreateDto
{
    public int FlightId { get; set; }
    public int CustomerId { get; set; }
    public string SeatNumber { get; set; }
    public string? ExtraReservations { get; set; }
}

// DTO for Fares (if needed as part of Flight response)
public class FareDto
{
    public int Id { get; set; }
    public float EconomyPrice { get; set; } // Assuming these exist on your Fare entity
    public float BusinessPrice { get; set; }
    public float FirstClassPrice { get; set; }
}

// DTO for Flight information relevant to a specific Booking
public class BookingFlightInfoDto
{
    public int Id { get; set; }
    public string FlightNumber { get; set; } // Assuming Flight has FlightNumber
    public DateTime DepartureTime { get; set; } // Assuming Flight has DepartureTime
    public DateTime ArrivalTime { get; set; } // Assuming Flight has ArrivalTime
    public FareDto Fares { get; set; } // Include if needed
                                       // Add other relevant Flight properties like Destination names etc.
                                       // *** Crucially, DO NOT add a List<BookingDto> here ***
}

// DTO for Customer information relevant to a specific Booking
public class BookingCustomerInfoDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } // Assuming Customer has FirstName
    public string LastName { get; set; } // Assuming Customer has LastName
    public string Email { get; set; } // Assuming Customer has Email
                                      // *** Crucially, DO NOT add a List<BookingDto> here ***
}

// The main DTO for the GetBooking response
public class BookingDetailDto
{
    public int Id { get; set; }
    public DateTime BookingTime { get; set; }
    public string SeatNumber { get; set; }
    public string SeatClass { get; set; } // Representing the SeatClass enum as a string
    public string Status { get; set; }    // Representing the BookingStatus enum as a string
    public string ExtraReservations { get; set; } // Include the extra info
    public BookingFlightInfoDto Flight { get; set; } // Embed flight DTO
    public BookingCustomerInfoDto Customer { get; set; } // Embed customer DTO
}

public class ModifyBookingDto
{
    public int NewFlightId { get; set; }
}
