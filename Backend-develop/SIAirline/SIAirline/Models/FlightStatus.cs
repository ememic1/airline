using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIAirline.Models
{
    public enum FlightStatus
    {
        Scheduled = 0,
        
        // Prvih 5 min nakon vremena polaska
        Departed = 1,

        InAir = 2,        
        
        // Prvih 5 min nakon vremena dolaska
        Landed = 3,
        Delayed = 4,
        Cancelled = 5,
        Diverted = 6,
        
        // Nakon 5 min nakon vremena dolaska
        Flown = 7
    }
}