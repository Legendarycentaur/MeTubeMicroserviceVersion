using AutoMapper;
using MeTube.Entity.DTOs;
using MeTube.Web.Entities;

namespace MeTube.Web.Profiles
{
    public class UserLikeProfile : Profile
    {
        public UserLikeProfile()
        {
            CreateMap<UserLike, LikeUserDto>().ReverseMap();

        }
    }
}