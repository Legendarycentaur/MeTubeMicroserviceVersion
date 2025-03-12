// using System.Net.Http.Json;
// using System.Text.Json.Serialization;
// using System.Text.Json;
// using MeTube.Entity.Entities;
// using MeTube.UI.Services;
// using MeTube.Entity.DTOs;
// using Microsoft.AspNetCore.Components;
// using Microsoft.AspNetCore.Mvc;
// using System.ComponentModel;
// using System.Runtime.CompilerServices;

// namespace MeTube.UI.ViewModels
// {
//     /// <summary>
//     /// Handles fetching and managing videos for the home page, including all available 
//     /// videos and personalized recommendations.
//     /// </summary>
//     public class HomeVM
//     {
       
//         private readonly HttpClient _http;
//         private readonly IRestService _restService;
//         private NavigationManager _navigationManager;

//         /// <summary>
//         /// List of all available videos.
//         /// </summary>
//         public List<Video> Videos{ get; set; } = new();

//         /// <summary>
//         /// List of recommended videos for the logged-in user.
//         /// </summary>
//         public List<Video> RecommendedVideos { get; set; } = new();

        
//         public HomeVM(HttpClient http, IRestService restService, NavigationManager navigationManager)
//         {
//             _http = http;
//             _restService = restService;
//             _navigationManager = navigationManager;
//         }
      

//         private bool _isLoaded = false;
//         public Video VideoDetails { get; set; }

//         /// <summary>
//         /// Fetches all available videos from the API and updates the video list.
//         /// Converts image paths to their correct URLs.
//         /// Ensures that videos are only fetched once per session to reduce unnecessary API calls.
//         /// </summary>


//         public async Task LoadVideosAsync()

//         {
//             if (_isLoaded) return;
//             _isLoaded = true;
//             try
//             {
             
//                 var videoList = await _restService.GetAsync<List<Video>>("https://localhost:5001/video/");

//                 if (videoList != null)
//                 {
                  
//                     Videos = videoList.Select(v =>
//                     {
//                         string imageUrl = _restService.GetImageUrl(v.ImagePath);
//                         Console.WriteLine($"✅ Video: {v.Title}, ImagePath från backend: {v.ImagePath}, Genererad URL: {imageUrl}");

//                         Video video = Video.Create(v.Title, v.Description, v.GenreId, v.UserId, v.VideoPath, imageUrl);
//                         video.Genre = v.Genre;
//                         video.Id = v.Id;
                     
//                         return video;
//                     }).ToList();

//                 }
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"❌ Error fetching videos: {ex.Message}");
//             }

//             _isLoaded = false;
//         }

//         /// <summary>
//         /// Fetches recommended videos for the logged-in user based on their liked videos.
//         /// If the user has not liked any videos, it falls back to general recommendations.
//         /// Ensures recommendations are only fetched once per session to optimize performance.
//         /// Also ensures that missing titles or descriptions are handled properly.
//         /// </summary>


//         public async Task LoadRecommendedVideosAsync(int userId)
//         {
//             if (_isLoaded) return;
//             _isLoaded = true;
//             try
//             {
//                 var recommendedList = await _restService.GetAsync<List<Video>>($"/video/recommendations/{userId}");
//                 if (recommendedList != null)
//                 {
//                     RecommendedVideos = recommendedList;

//                     foreach (var video in RecommendedVideos)
//                     {
//                         video.ImagePath = _restService.GetImageUrl(video.ImagePath);
//                         video.Title ??= "Unknown Title";
//                         video.Description ??= "No description available";
//                     }
                  
//                 }
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"❌ Error fetching recommended videos: {ex.Message}");
//             }
//             _isLoaded = false;
//         }

//     }

// }

