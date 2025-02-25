using System;
using AutoMapper;
using MeTube.VideoUpload.Entities;

namespace MeTube.VideoUpload.profiles;

public class VideoUploadedDTOProfile : Profile
{
    public VideoUploadedDTOProfile(){
        CreateMap<Video,VideoDataDTO>().ReverseMap();
    }
}
