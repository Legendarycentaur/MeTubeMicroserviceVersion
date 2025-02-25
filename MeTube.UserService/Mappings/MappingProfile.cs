using System;
using AutoMapper;
using MeTube.UserService.DTOs;
using MeTube.UserService.Entities;
namespace MeTube.UserService.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserIdentiferDTO>().ReverseMap();
        CreateMap<User, BasicUserDTO>().ReverseMap();
        CreateMap<User, CreateUserDTO>().ReverseMap();
    }
}
