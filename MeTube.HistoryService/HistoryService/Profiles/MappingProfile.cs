using AutoMapper;
using HistoryService.Entities;

namespace HistoryService.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<History, History>().ReverseMap();
        }
    }
}
