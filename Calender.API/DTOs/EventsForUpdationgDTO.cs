namespace Calender.API;
public class EventsForUpdatingDTO
{
   public string Title { get; set; }
    public DateTime StartDateTimeUtc { get; set; }
    public int DurationMinutes { get; set; }
}