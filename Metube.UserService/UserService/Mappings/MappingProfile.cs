using System;
using AutoMapper;
using MeTube.UserService.DTOs;
using UserService.DTOs;
using UserService.Entities;
using UserService.Messages;
namespace UserService.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserIdentiferDTO>()
        .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.Title)).ReverseMap();
        CreateMap<User, BasicUserDTO>().ReverseMap();
        // CreateMap<User, CreateUserDTO>().ReverseMap();
        CreateMap<User, UserDTO>()
        .ForMember(dest=>dest.Role, from=>from.MapFrom(src=>src.Role.Title)).ReverseMap();
        
        CreateMap<CreateUserDTO, User>()
        .ForMember(dest=> dest.RoleId, opt => opt.MapFrom(src => int.Parse(src.Role)))
        .ForMember(dest => dest.Role, opt => opt.Ignore());;
    }
}
