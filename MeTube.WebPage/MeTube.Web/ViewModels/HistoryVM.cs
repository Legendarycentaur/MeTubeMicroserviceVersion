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

        public ObservableCollection<Video> WatchedVideosItems { get; set; } = new ObservableCollection<Video>();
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
           
            var historyList = await _restService.GetAsync<List<History>>(getUrl);
            if(historyList == null)
            {
                WatchedVideosItems = new ObservableCollection<Video>();
                return;
            }
            var videoIds = historyList.Select(x => x.VideoId).ToList();
        
            
                var GetVideoMetadata = await _restService.PostAsync<List<int>>("Videos/GetVideoMetadata", videoIds);
                if(GetVideoMetadata.IsSuccessStatusCode)
                {
                     List<Video> Videos = await GetVideoMetadata.Content.ReadFromJsonAsync<List <Video>>();
                     WatchedVideosItems = new ObservableCollection<Video>(Videos);
                }
                else{

                    Console.WriteLine("Error fetching video metadata");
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
                WatchedVideosItems = new ObservableCollection<Video>(WatchedVideosItems);
            }
            else
            {
                var filteredList = WatchedVideosItems
                    .Where(x => x.Id.ToString().Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                WatchedVideosItems = new ObservableCollection<Video>(filteredList);
            }
        }
    }
}
