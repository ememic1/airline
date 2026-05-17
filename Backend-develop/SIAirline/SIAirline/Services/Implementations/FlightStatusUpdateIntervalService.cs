public class FlightStatusUpdateIntervalService
{
    private TimeSpan _interval;
    public TimeSpan Interval
    {
        get => _interval;
        set
        {
            _interval = value > TimeSpan.Zero ? value : TimeSpan.FromMinutes(1);
        }
    }

    public FlightStatusUpdateIntervalService()
    {
        Interval = TimeSpan.FromMinutes(1); // Default interval
    }
}