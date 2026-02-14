
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Calender.API;

public static class EndpointRouteBuilderExtensions
{
    public static void RegisterEventsEndpoints(this IEndpointRouteBuilder endpointRouteBuilder)
    {
        endpointRouteBuilder.MapGet("getevent/{EventId:int}",
        (int EventId) => $"the {EventId} has Done")
    .WithOpenApi(operation =>
    {
        operation.Deprecated = true;
        return operation;
    })
    .WithSummary("this endpoint deprecated")
    .WithDescription("use /event/{eventId}");

        var EventGroups = endpointRouteBuilder.MapGroup("/events");
        var EventsGroupsById = EventGroups.MapGroup("/{eventId:int}");
        var EventsGroupByTitle = EventGroups.MapGroup("/{title}");

        var EventsGroupByDate = EventGroups.MapGroup("/{date:datetime}");

        EventGroups.MapGet("", EventsHandeler.GetEventsAsync).WithOpenApi()
        .WithSummary("Get all events")
        .WithDescription("Returns all events");

        EventGroups.MapPost("", EventsHandeler.CreateEventsAsync);
        EventsGroupsById.MapGet("", EventsHandeler.GetEventsById).WithName("GetEvents").
        AllowAnonymous();
        EventsGroupByTitle.MapGet("", EventsHandeler.GetEventssByTitle).AllowAnonymous();
        EventGroups.MapPut("", EventsHandeler.UpdateEventsAsync).AllowAnonymous();;
        EventsGroupsById.MapDelete("", EventsHandeler.DeleteEventsAsync).AllowAnonymous();;
        EventsGroupByDate.MapGet("", EventsHandeler.GetEventsByDate).AllowAnonymous();;
        EventGroups.MapGet("/by-range", EventsHandeler.GetEventsByDateRange)
        .WithOpenApi()
        .WithSummary("Get events by date range")
        .WithDescription("Returns events occurring between start and end dates");

    }
}