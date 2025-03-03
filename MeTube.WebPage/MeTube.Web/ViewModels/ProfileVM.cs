// using AutoMapper;
// using MeTube.Entity.DTOs;
// using MeTube.Entity.Entities;
// using MeTube.UI.Services;
// using Microsoft.AspNetCore.Identity;
// using System.Collections.ObjectModel;
// using System.Runtime.CompilerServices;

// namespace MeTube.UI.ViewModels
// {
//     /// <summary>
//     /// Handles user profile data and interactions.
//     /// </summary>
//     public class ProfileVM
//     {
//         public string Email { get; set; }
//         public string Password { get; set; }
//         public int TotalLikedVideos { get; set; }

//         public string passwordtype = "password";
       
//         public List<Video> videos { get; set; } = new List<Video>() {};


//         private IRestService _restService;
//         private readonly IMapper _mapper;
//         private readonly CustomAuthenticationService _AuthService;
//         public ProfileVM(IRestService restService, IMapper mapper, CustomAuthenticationService AuthService)
//         {
//             _restService = restService;
//             _mapper = mapper;
//             _AuthService = AuthService;
            
//         }

//         /// <summary>
//         /// Fetches details of the currently logged-in user from the API and updates profile properties.
//         /// </summary>
//         public async Task GetUserDetails()
//         {
//             try { 
//                 string getUrl = $"/user/getuserbyauthorization";
//                 UserDTO userDTOs = await _restService.GetAsync<UserDTO>(getUrl);
//                 User user = _mapper.Map<User>(userDTOs);
//                 Email = user.Email;
//                 Password = user.Password;
//                 TotalLikedVideos = user.totalLikes;
//             }
//             catch
//             {

//             }
//         }
//         /// <summary>
//         /// Toggles password visibility between "password" and "text".
//         /// </summary>
//         public async Task ChangePasswordView()
//         {
//             if(passwordtype == "password")
//             {
//                 passwordtype = "text";
//             }
//             else
//             {
//                 passwordtype = "password";
//             }
//         }

//         /// <summary>
//         /// Retrieves all videos uploaded by the logged-in user.
//         /// Updates the video list and sets correct image URLs.
//         /// </summary>
//         public async Task GetVideosForUser()
//         {
//             try
//             {
//                 string getUrl = "/video/getvideosbyuser";
//                 var result = await _restService.GetAsync<List<Video>>(getUrl);
//                 if (result != null)
//                 {
//                     foreach (var video in result)
//                     {
//                         video.ImagePath = _restService.GetImageUrl(video.ImagePath); 
//                     }
//                     videos = result; 
//                 }
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"❌ Error fetching videos: {ex.Message}");
//             }
//         }

//         /// <summary>
//         /// Removes a video by its ID and refreshes the user's video list.
//         /// </summary>
//         public async Task RemoveVideoUser(int videoId)
//         {
//             string getUrl = $"/video/{videoId}";
//             await _restService.DeleteAsync(getUrl);

//             await GetVideosForUser();
//         }
//     }
// }
