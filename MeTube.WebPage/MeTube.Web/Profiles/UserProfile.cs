using System;
using AutoMapper;
using MeTube.Web.Entities;
namespace MeTube.Web.Profiles;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, AuthenticatedUser>().ReverseMap();
    }
}
