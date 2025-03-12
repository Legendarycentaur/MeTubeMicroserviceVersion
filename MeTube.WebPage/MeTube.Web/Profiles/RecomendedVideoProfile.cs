using System;
using AutoMapper;
using MeTube.Web.DTOs;
using MeTube.Web.Entities;

namespace MeTube.Web.Profiles;

public class RecomendedVideoProfile: Profile
{
    public RecomendedVideoProfile()
    {
        CreateMap<VideoRecommendedDTO,VideoRecomended>()
            .ForMember(dest => dest.GenreName, opt => opt.MapFrom(src => src.Genre))
            .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author));
    }
}
