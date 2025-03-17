using AutoMapper;
using MeTube.Web.Entities;
using MeTube.Web.DTOs;
namespace MeTube.Web.Profiles;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, AuthenticatedUser>().ReverseMap();
        CreateMap<User, UserDTO>().ReverseMap();
    }
}
