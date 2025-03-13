using System;
using AutoMapper;
using MeTube.VideoUpload.DTOs;
using MeTube.VideoUpload.Entities;

namespace MeTube.VideoUpload.profiles;

public class VideoRecomendedProfile: Profile
{
    public VideoRecomendedProfile()
    {
        CreateMap<Video,VideoRecommendedDTO>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Author, opt => opt.MapFrom(src => string.Empty))//will have to change this
            .ForMember(dest => dest.Genre, opt => opt.MapFrom(src => string.Empty))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title)); //will have to change this
    }
}
