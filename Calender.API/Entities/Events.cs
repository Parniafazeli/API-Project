using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace Calender.API;
public class Events
{
    [Key]
    public int Id { get; set; }
    [Required]
    [MaxLength(100)]
    public required String Title { get; set; }
    public DateTime StartDateTimeUtc { get; set; }
    public int DurationMinutes { get; set; }

    public Events() { }
    [SetsRequiredMembers]
    public Events(int id, string title, DateTime time, int minutes)
    {
        Id = id;
        Title = title;
        StartDateTimeUtc = time;
        DurationMinutes = minutes;
    }

}