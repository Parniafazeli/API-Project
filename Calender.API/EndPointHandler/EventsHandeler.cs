using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Calender.API;


public static class EventsHandeler
{
    public static async Task<Results<NoContent, Ok<IEnumerable<EventsDto>>>> GetEventsAsync(EventsContext context,
    IMapper mapper
    
    )
    {
        var eventitem = await context.Event.ToListAsync();
                            

        if (eventitem.Count <= 0 || eventitem == null)
        {
            return TypedResults.NoContent();
        }
        else
        {
            return TypedResults.Ok(mapper.Map<IEnumerable<EventsDto>>(eventitem));
        }
    }

    public static async Task<Results<NotFound, Ok<EventsDto>>> GetEventsById(
      EventsContext context,
      IMapper mapper,
      int eventId)
    {
        var Result = await context.Event.FirstOrDefaultAsync(x => x.Id == eventId);
        if (Result == null)
            return TypedResults.NotFound();

        return TypedResults.Ok(mapper.Map<EventsDto>(Result));
    }
    public static async Task<Results<NotFound, Ok<EventsDto>>> GetEventssByTitle(
      EventsContext context,
      IMapper mapper,
      string title)
    {
        var Result = await context.Event.FirstOrDefaultAsync(x => x.Title.ToLower() == title.ToLower());
        if (Result == null)
            return TypedResults.NotFound();

        return TypedResults.Ok(mapper.Map<EventsDto>(Result));
    }

    public static async Task<CreatedAtRoute<EventsDto>> CreateEventsAsync(
      EventsContext context,
      IMapper mapper,
      [FromBody] EventsForCreatingDTO eventForCreatingDTO)
    {
        var newevent = mapper.Map<Events>(eventForCreatingDTO);
        context.Add(newevent);
        await context.SaveChangesAsync();

        var result = mapper.Map<EventsDto>(newevent);
        return TypedResults.CreatedAtRoute(result, "GetEvents", new { EventsId = result.Id });
    }

    public static async Task<Results<NotFound, Ok>> UpdateEventsAsync(
     EventsContext context,
     IMapper mapper,
     int id,
     [FromBody] EventsForUpdatingDTO eventForUpdatingDTO)
    {
        var selectedevents = await context.Event.FirstOrDefaultAsync(x => x.Id == id);
        if (selectedevents == null)
            return TypedResults.NotFound();

        mapper.Map(eventForUpdatingDTO, selectedevents);

        await context.SaveChangesAsync();

        return TypedResults.Ok();
    }

    public static async Task<Results<NotFound, Ok>> DeleteEventsAsync(
     EventsContext context,
     [FromRoute(Name = "eventId")] int id)
    {
        var deletedevents = await context.Event.FirstOrDefaultAsync(x => x.Id == id);
        if (deletedevents == null)
            return TypedResults.NotFound();

        context.Event.Remove(deletedevents);

        await context.SaveChangesAsync();

        return TypedResults.Ok();
    }
    public static async Task<Results<NotFound, Ok<List<EventsDto>>>> GetEventsByDate(
        EventsContext context,
         IMapper mapper,
        DateTime date)

    {
        var selectedevents = await context.Event.Where(x => x.StartDateTimeUtc.Date == date.Date).ToListAsync();
        if (!selectedevents.Any())
        {
            return TypedResults.NotFound();
        }
        return TypedResults.Ok(mapper.Map<List<EventsDto>>(selectedevents));
    }
    public static async Task<Results<NotFound, Ok<List<EventsDto>>>> GetEventsByDateRange(
        EventsContext context,
        IMapper mapper,
        DateTime start,
        DateTime end)
    {
        var selectedevent = await context.Event.Where(x => x.StartDateTimeUtc.Date >= start.Date && x.StartDateTimeUtc.Date <= end.Date)
        .ToListAsync();
        if (selectedevent == null)
        {
            return TypedResults.NotFound();
        }
        return TypedResults.Ok(mapper.Map<List<EventsDto>>(selectedevent));

    }

}
