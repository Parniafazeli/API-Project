using Microsoft.EntityFrameworkCore;

namespace Calender.API;

public class EventsContext : DbContext
{
    public EventsContext(DbContextOptions<EventsContext> options) : base(options)
    {

    }
    public DbSet<Events> Event { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Events>().HasData(
         new Events
         {
             Id = 1,
             Title = "Dentist Appointment",
             StartDateTimeUtc = new DateTime(2024, 5, 18, 12, 0, 0, DateTimeKind.Utc),
             DurationMinutes = 180
         },
         new Events
         {
             Id = 2,
             Title = "Advanced Programming Class",
             StartDateTimeUtc = new DateTime(2024, 4, 5, 3, 0, 0, DateTimeKind.Utc),
             DurationMinutes = 90
         },
         new Events
         {
             Id = 3,
             Title = " Programming ",
             StartDateTimeUtc = new DateTime(2024, 4, 7, 3, 0, 0, DateTimeKind.Utc),
             DurationMinutes = 90
         },
         new Events
         {
             Id = 4,
             Title = "meeting friends",
             StartDateTimeUtc = new DateTime(2024, 4, 9, 3, 0, 0, DateTimeKind.Utc),
             DurationMinutes = 120,

         },
         new Events
         {
            Id = 5, Title = "Workshop", 
                StartDateTimeUtc = new DateTime(2024, 6, 11, 14, 0, 0, DateTimeKind.Utc),
                DurationMinutes = 120
         },
         new Events
         {
            Id = 6, Title = "Lunch", 
                StartDateTimeUtc = new DateTime(2024, 6, 10, 13, 0, 0, DateTimeKind.Utc),
                DurationMinutes = 45
         },
         new Events
         {
            Id = 7, Title = "sleeping", 
                StartDateTimeUtc = new DateTime(2024, 6, 12, 13, 0, 0, DateTimeKind.Utc),
                DurationMinutes = 75
         },
         new Events { Id = 8, Title = "Client Project Presentation", StartDateTimeUtc = new DateTime(2024, 6, 22, 15, 30, 0, DateTimeKind.Utc), DurationMinutes = 90 },
        
        new Events { Id = 9, Title = "Hangout with Friends", StartDateTimeUtc = new DateTime(2024, 6, 14, 16, 0, 0, DateTimeKind.Utc), DurationMinutes = 120 },
        new Events { Id = 10, Title = "Weekly Grocery Shopping", StartDateTimeUtc = new DateTime(2024, 6, 12, 17, 0, 0, DateTimeKind.Utc), DurationMinutes = 90 },
        new Events { Id = 11, Title = "Movie Night", StartDateTimeUtc = new DateTime(2024, 6, 19, 20, 0, 0, DateTimeKind.Utc), DurationMinutes = 150 },
        
        new Events { Id = 12, Title = "Gym Workout", StartDateTimeUtc = new DateTime(2024, 6, 10, 7, 0, 0, DateTimeKind.Utc), DurationMinutes = 60 },
        new Events { Id = 13, Title = "Yoga Class", StartDateTimeUtc = new DateTime(2024, 6, 13, 6, 30, 0, DateTimeKind.Utc), DurationMinutes = 45 },
        new Events { Id = 14, Title = "Morning Run", StartDateTimeUtc = new DateTime(2024, 6, 16, 6, 0, 0, DateTimeKind.Utc), DurationMinutes = 30 },
        
        new Events { Id = 15, Title = "Family Dinner", StartDateTimeUtc = new DateTime(2024, 6, 21, 19, 0, 0, DateTimeKind.Utc), DurationMinutes = 90 },
        new Events { Id = 16, Title = "Parent-Teacher Conference", StartDateTimeUtc = new DateTime(2024, 6, 24, 16, 30, 0, DateTimeKind.Utc), DurationMinutes = 30 },
        
        new Events { Id = 17, Title = "Concert", StartDateTimeUtc = new DateTime(2024, 6, 28, 20, 0, 0, DateTimeKind.Utc), DurationMinutes = 180 },
        new Events { Id = 18, Title = "Museum Visit", StartDateTimeUtc = new DateTime(2024, 6, 29, 11, 0, 0, DateTimeKind.Utc), DurationMinutes = 120 },
        
        new Events { Id = 19, Title = "Flight to Conference", StartDateTimeUtc = new DateTime(2024, 6, 30, 6, 45, 0, DateTimeKind.Utc), DurationMinutes = 90 },
        new Events { Id = 20, Title = "Conference Keynote", StartDateTimeUtc = new DateTime(2024, 7, 1, 9, 0, 0, DateTimeKind.Utc), DurationMinutes = 60 }
    );
            

    }
}