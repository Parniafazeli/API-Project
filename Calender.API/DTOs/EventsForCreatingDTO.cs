namespace Calender.API;

public class EventsForCreatingDTO
{
    public required string title { get; set; }
    public DateTime StartDateTimeUtc { get; set; }
    public int DurationMinutes { get; set; }

}