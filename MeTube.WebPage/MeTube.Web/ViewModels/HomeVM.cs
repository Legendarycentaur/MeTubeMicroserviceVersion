using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Text.Json;
using MeTube.Web.Entities;
using MeTube.Web.Services;
using MeTube.Web.Services.IServices;
// using MeTube.Entity.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using AutoMapper;
using MeTube.Web.DTOs;

namespace MeTube.Web.ViewModels
{
    /// <summary>
    /// Handles fetching and managing videos for the home page, including all available 
    /// videos and personalized recommendations.
    /// </summary>
    public class HomeVM
    {
       
        private readonly HttpClient _http;
        private readonly IRestService _restService;
        private IMapper _mapper;
        private NavigationManager _navigationManager;

        /// <summary>
        /// List of all available videos.
        /// </summary>
        public List<VideoRecomended> Videos{ get; set; } = new();

        /// <summary>
        /// List of recommended videos for the logged-in user.
        /// </summary>
        public List<VideoRecomended> RecommendedVideos { get; set; } = new();

        public int amount = 5;
        public HomeVM(HttpClient http, IRestService restService, NavigationManager navigationManager, IMapper mapper)
        {
            _http = http;
            _restService = restService;
            _navigationManager = navigationManager;
            _mapper = mapper;
        }
      

        private bool _isLoaded = false;
        public Video VideoDetails { get; set; }

        /// <summary>
        /// Fetches all available videos from the API and updates the video list.
        /// Converts image paths to their correct URLs.
        /// Ensures that videos are only fetched once per session to reduce unnecessary API calls.
        /// </summary>


        public async Task LoadVideosAsync()

        { 
            if (_isLoaded) return;
            _isLoaded = true;
            try
            {
             
                var videoList =  _mapper.Map<List<VideoRecomended>>(await _restService.GetAsync<List<VideoRecommendedDTO>>("videos/GetAllVideos"));

                if (videoList != null)
                { 
                    Videos = await LoadImages(videoList);
                //     Videos = videoList.Select(v =>
                //     {
                //         // Console.WriteLine($"✅ Video: {v.Title}, ImagePath från backend: {v.imagePath}, Genererad URL: {imageUrl}");
                //         VideoRecomended video = VideoRecomended.Create(v.Id, v.GenreName, v.Title, v.AuthorName, basevideourl + $"/streamImage/{v.Id}");        
                //         return video;
                //     }).ToList();

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error fetching videos: {ex.Message}");
            }

            _isLoaded = false;
        }

        

        /// <summary>
        /// Fetches recommended videos for the logged-in user based on their liked videos.
        /// If the user has not liked any videos, it falls back to general recommendations.
        /// Ensures recommendations are only fetched once per session to optimize performance.
        /// Also ensures that missing titles or descriptions are handled properly.
        /// </summary>


        public async Task LoadRecommendedVideosAsync(int userId)
        {

            if (_isLoaded) return;
            _isLoaded = true;
            try
            {
             
                List<VideoRecomended> videoList =  _mapper.Map<List<VideoRecomended>>(
                    await (await _restService.PostAsync($"Videos/GetRecomendedVideos/{amount}", userId))
                    .Content.ReadFromJsonAsync<List<VideoRecommendedDTO>>());

                if (videoList != null)
                { 
                    RecommendedVideos = await LoadImages(videoList);
                }
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error fetching videos: {ex.Message}");
            }

            _isLoaded = false;

            // if (_isLoaded) return;
            // _isLoaded = true;
            // try
            // {
            //     HttpResponseMessage response = await _restService.PostAsync($"Videos/GetRecomendedVideos/{amount}", userId);
            //     var recommendedList = await response.Content.ReadFromJsonAsync<List<Video>>();
            //     if (recommendedList != null)
            //     {
            //         RecommendedVideos = recommendedList;

            //         foreach (var video in RecommendedVideos)
            //         {
            //             video.ImagePath = _restService.GetImageUrl(video.ImagePath);
            //             video.Title ??= "Unknown Title";
            //             video.Description ??= "No description available";
            //         }
                  
            //     }
            // }
            // catch (Exception ex)
            // {
            //     Console.WriteLine($"❌ Error fetching recommended videos: {ex.Message}");
            // }
            // _isLoaded = false;
        }
        public async Task<List<VideoRecomended>?> LoadImages(List<VideoRecomended> VideoList){
            string basevideourl = Environment.GetEnvironmentVariable("VIDEO_API_URL") ?? throw new Exception("VIDEO_API_URL not set");
            if (VideoList != null)
                { 
                    return VideoList.Select(v =>
                    {
                        // Console.WriteLine($"✅ Video: {v.Title}, ImagePath från backend: {v.imagePath}, Genererad URL: {imageUrl}");
                        VideoRecomended video = VideoRecomended.Create(v.Id, v.GenreName, v.Title, v.AuthorName, basevideourl + $"/streamImage/{v.Id}");        
                        return video;
                    }).ToList();
            }
            return null;
        }

    }

}

