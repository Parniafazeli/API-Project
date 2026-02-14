namespace Calender.API;

public class EventsDto
{
    public int Id { get; set; }
    public required String Title { get; set; }
    public DateTime StartDateTimeUtc { get; set; }
}