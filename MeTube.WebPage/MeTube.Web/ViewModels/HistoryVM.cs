using System.Collections.ObjectModel;
using AutoMapper;
using MeTube.Web.Entities;
using MeTube.Web.Services.IServices;
using Microsoft.AspNetCore.Components.Web;
using System.Threading.Tasks;
using System.Linq;

namespace MeTube.Web.ViewModels
{
    public class HistoryVM
    {
        private readonly IRestService _restService;
        private readonly IMapper _mapper;
        
        public event Action OnChange;
        private void NotifyStateChanged() => OnChange?.Invoke();
        public ObservableCollection<Video> WatchedVideosItems { get; set; } = new ObservableCollection<Video>();
        private List<Video> _allVideos = new List<Video>();
        public string SearchTerm { get; set; } = string.Empty;
        private int _userId;

        public HistoryVM(IRestService restService, IMapper mapper)
        {
            _restService = restService;
            _mapper = mapper;
        }

        /// <summary>
        /// Fetches user history from MeTube.HistoryService.
        /// </summary>
      public async Task Populate(int userId)
{
    _userId = userId;
    string getUrl = $"history/{userId}";
   
    Console.WriteLine($"Fetching history for userId: {userId}");
    var videoIds = await _restService.GetAsync<List<int>>(getUrl);

    if (videoIds == null || !videoIds.Any())
    {
        Console.WriteLine("No history found for this user.");
        //WatchedVideosItems = new ObservableCollection<Video>();
        WatchedVideosItems.Clear();
        _allVideos.Clear();
        return;
    }

    Console.WriteLine($"Retrieved {videoIds.Count} video IDs: {string.Join(", ", videoIds)}");

    var videoMetadataResponse = await _restService.PostAsync("Videos/getvideometadata", videoIds);

    if (videoMetadataResponse.IsSuccessStatusCode)
    {
        try
        {
            List<Video> videos = await videoMetadataResponse.Content.ReadFromJsonAsync<List<Video>>();

            if (videos != null && videos.Any())
            {
                Console.WriteLine($"Fetched {videos.Count} videos from Video API.");
               
                foreach (var video in videos)
                {
                    video.ImagePath = _restService.GetImageUrl(video.ImagePath);
                    Console.WriteLine($"Updated ImagePath: {video.ImagePath}");
                }
                 _allVideos = new List<Video>(videos);
                WatchedVideosItems = new ObservableCollection<Video>(videos);
            }
            else
            {
                //Console.WriteLine("Received empty video list from Video API.");
                //WatchedVideosItems = new ObservableCollection<Video>();
                 WatchedVideosItems.Clear();
                _allVideos.Clear();
            }
           

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error parsing video metadata: {ex.Message}");
            //WatchedVideosItems = new ObservableCollection<Video>();
             WatchedVideosItems.Clear();
            _allVideos.Clear();
        }
    }
    else
    {
        Console.WriteLine($"Error fetching video metadata. HTTP Status: {videoMetadataResponse.StatusCode}");
        WatchedVideosItems = new ObservableCollection<Video>();
    }
}


        

        /// <summary>
        /// Deletes a history record from MeTube.HistoryService.
        /// </summary>
        public async Task DeleteItemAsync(Video video)
        {
            string deleteUrl = $"history/{_userId}/{video.Id}";

            try
            {
                WatchedVideosItems.Remove(video);
                await _restService.DeleteAsync(deleteUrl);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting history: {ex.Message}");
            }
        }

        public void HandleSubmit()
        {
            SearchTerm = SearchTerm?.Trim() ?? "";
            HandleSearch();
        }

        public void HandleKeyInput(KeyboardEventArgs e)
        {
            if (e.Key == "Enter") HandleSearch();
        }

        public void HandleSearch()
        {
            FilterHistory(SearchTerm);
        }

        /// <summary>
        /// Filters history based on search input.
        /// </summary>
        private void FilterHistory(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                WatchedVideosItems = new ObservableCollection<Video>(_allVideos);
            }
            else
            {
                var filteredList = _allVideos
                    .Where(x => x.Title.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();

                Console.WriteLine($"Found {filteredList.Count} matching videos");    

                WatchedVideosItems = new ObservableCollection<Video>(filteredList);
            }
            
            NotifyStateChanged();
        }
    }
}
