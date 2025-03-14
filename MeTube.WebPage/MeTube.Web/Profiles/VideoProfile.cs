using System;
using AutoMapper;
using MeTube.Web.Entities;

namespace MeTube.Web.profiles;

public class VideoUploadedDTOProfile : Profile
{
    public VideoUploadedDTOProfile(){
        CreateMap<Video,VideoDataDTO>().ReverseMap();
    }
}
