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

        public ObservableCollection<History> HistoryItems { get; set; } = new ObservableCollection<History>();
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
            string getUrl = $"/history/{userId}";

            var historyList = await _restService.GetAsync<List<History>>(getUrl);
            if (historyList != null)
            {
                HistoryItems = new ObservableCollection<History>(historyList);
            }
        }

        /// <summary>
        /// Deletes a history record from MeTube.HistoryService.
        /// </summary>
        public async Task DeleteItemAsync(History history)
        {
            string deleteUrl = $"/history/{_userId}/{history.VideoId}";

            try
            {
                HistoryItems.Remove(history);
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
                HistoryItems = new ObservableCollection<History>(HistoryItems);
            }
            else
            {
                var filteredList = HistoryItems
                    .Where(x => x.VideoId.ToString().Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                HistoryItems = new ObservableCollection<History>(filteredList);
            }
        }
    }
}
