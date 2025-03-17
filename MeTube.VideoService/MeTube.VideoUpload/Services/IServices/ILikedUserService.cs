using System;
using MeTube.VideoUpload.Entities;

namespace MeTube.VideoUpload.Services.IServices;

public interface ILikedUserService
{
    Task<BasicUser?> GetLikedUser(int userId);
}
