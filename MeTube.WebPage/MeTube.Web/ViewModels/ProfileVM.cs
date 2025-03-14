using AutoMapper;
using MeTube.Entity.DTOs;
using MeTube.Web.DTOs;
using MeTube.Web.Entities;
using MeTube.Web.Services;
using MeTube.Web.Services.IServices;
using Microsoft.AspNetCore.Identity;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace MeTube.Web.ViewModels
{
    /// <summary>
    /// Handles user profile data and interactions.
    /// </summary>
    public class ProfileVM
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
       

        public string passwordtype = "password";
       
        public List<Video> videos { get; set; } = new List<Video>() {};


        private IRestService _restService;
        private readonly IMapper _mapper;
        private readonly CustomAuthenticationService _AuthService;
        public ProfileVM(IRestService restService, IMapper mapper, CustomAuthenticationService AuthService)
        {
            _restService = restService;
            _mapper = mapper;
            _AuthService = AuthService;
            
        }

        /// <summary>
        /// Fetches details of the currently logged-in user from the API and updates profile properties.
        /// </summary>
        public async Task GetUserDetails(int userId)
        {
            try { 
                string getUrl = $"users/getuser/{userId}";
                UserDTO userDTOs = await _restService.GetAsync<UserDTO>(getUrl);
                User user = _mapper.Map<User>(userDTOs);
                if (user == null)
                {
                    Role = "User not found";
                    Email = "Please Try again";
                    return;
                }
                
                Email = user.Email;
                Password = user.Password;
                Role = user.Role;
            }
            catch
            {

            }
        }
        /// <summary>
        /// Toggles password visibility between "password" and "text".
        /// </summary>
        public async Task ChangePasswordView()
        {
            if(passwordtype == "password")
            {
                passwordtype = "text";
            }
            else
            {
                passwordtype = "password";
            }
        }

        /// <summary>
        /// Retrieves all videos uploaded by the logged-in user.
        /// Updates the video list and sets correct image URLs.
        /// </summary>
        public async Task GetVideosForUser(int userId)
        {
            string basevideourl = Environment.GetEnvironmentVariable("VIDEO_API_URL") ?? throw new Exception("VIDEO_API_URL not set");
            try
            {
                string getUrl = $"videos/getvideosbyuser/{userId}";
                var result = _mapper.Map<List<Video>>(await _restService.GetAsync<List<VideoDataDTO>>(getUrl));
                if (result != null)
                {
                    foreach (var video in result)
                    {
                        video.ImagePath = basevideourl + $"/streamImage/{video.Id}";
                    }
                    videos = result;
                    // videos = _mapper.Map<List<Video>>(result); 
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error fetching videos: {ex.Message}");
            }
        }

        /// <summary>
        /// Removes a video by its ID and refreshes the user's video list.
        /// </summary>
        public async Task RemoveVideoUser(int videoId, int userId)
        {
            string getUrl = $"videos/{videoId}";
            await _restService.DeleteAsync(getUrl);

            await GetVideosForUser(userId);
        }
    }
}
