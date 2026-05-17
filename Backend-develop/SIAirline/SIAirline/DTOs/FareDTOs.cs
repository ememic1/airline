using System.ComponentModel.DataAnnotations;

public class FareFlightNumberListDTO
{
    [Required]
    public required string FareCode { get; set; }
    public float EconomyPrice { get; set; }
    public float BusinessPrice { get; set; }
    public float FirstClassPrice { get; set; }
    [Required]
    public DateTime ValidFrom { get; set; }
    [Required]
    public DateTime ValidTo { get; set; }
    public string[]? FlightNumbers { get; set; }
    public int? BronzeTierDiscount { get; set; }
    public int? SilverTierDiscount { get; set; }
    public int? GoldTierDiscount { get; set; }
    public int? PlatinumTierDiscount { get; set; }
    public int? DiamondTierDiscount { get; set; }
}

public class FareFormDTO
{
    [Required]
    public required string FareCode { get; set; }

    [Required]
    public required int AirlineId { get; set; }

    public int RangeFrom { get; set; }

    public int RangeTo { get; set; }

    public int DestinationIdFrom { get; set; }

    public int DestinationIdTo { get; set; }

    public float EconomyPrice { get; set; }

    public float BusinessPrice { get; set; }

    public float FirstClassPrice { get; set; }

    [Required]
    public DateTime ValidFrom { get; set; } // Start date of validity period

    [Required]
    public DateTime ValidTo { get; set; } // End date of validity period

    public int[]? SingleFlights { get; set; }
    public int? BronzeTierDiscount { get; set; }
    public int? SilverTierDiscount { get; set; }
    public int? GoldTierDiscount { get; set; }
    public int? PlatinumTierDiscount { get; set; }
    public int? DiamondTierDiscount { get; set; }
}

public class FarePutDTO
{
    public float? EconomyPrice { get; set; }
    public float? BusinessPrice { get; set; }
    public float? FirstClassPrice { get; set; }
    public int? BronzeTierDiscount { get; set; }
    public int? SilverTierDiscount { get; set; }
    public int? GoldTierDiscount { get; set; }
    public int? PlatinumTierDiscount { get; set; }
    public int? DiamondTierDiscount { get; set; }
}