using AutoMapper;

namespace Calender.API;
public class EventsProfile : Profile
{
    public EventsProfile()
    {
        CreateMap<Events, EventsDto>().ReverseMap();
        CreateMap<Events, EventsForCreatingDTO>().ReverseMap();
        CreateMap<Events, EventsForUpdatingDTO>().ReverseMap();

    }
}