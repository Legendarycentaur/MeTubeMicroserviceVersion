using AutoMapper;
using HistoryService.Entities;

namespace MeTube.HistoryService.Profiles
{
    public class MappingProfile : AutoMapper.Profile
    {
        public MappingProfile()
        {
            CreateMap<History, History>().ReverseMap();
        }
    }
}

