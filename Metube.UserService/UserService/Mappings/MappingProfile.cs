using System;
using AutoMapper;
using UserService.DTOs;
using UserService.Entities;
namespace UserService.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserIdentiferDTO>().ReverseMap();
        CreateMap<User, BasicUserDTO>().ReverseMap();
        CreateMap<User, CreateUserDTO>().ReverseMap();
    }
}
