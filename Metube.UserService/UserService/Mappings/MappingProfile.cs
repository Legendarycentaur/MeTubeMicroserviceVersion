using System;
using AutoMapper;
using UserService.DTOs;
using UserService.Entities;
namespace UserService.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserIdentiferDTO>()
        .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.Title)).ReverseMap();
        CreateMap<User, BasicUserDTO>().ReverseMap();
        CreateMap<User, CreateUserDTO>().ReverseMap();
    }
}
