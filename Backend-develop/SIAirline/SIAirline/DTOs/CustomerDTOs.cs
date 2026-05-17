public record CustomerDto
{
    public int Id { get; init; }
    public string FirstName { get; init; }
    public string LastName { get; init; }
    public string Username { get; init; }
    public string Email { get; init; }
    public int LoyaltyId { get; init; }
    public double LoyaltyPoints { get; init; }
    public int LoyaltyClass { get; init; } // Assuming LoyaltyClass is an enum with integer values
}
