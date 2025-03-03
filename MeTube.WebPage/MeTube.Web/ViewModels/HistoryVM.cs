// using System.Collections.ObjectModel;
// using AutoMapper;
// using MeTube.Entity.DTOs;
// using MeTube.Entity.Entities;
// using MeTube.UI.Services;
// using Microsoft.AspNetCore.Components.Web;

// namespace MeTube.UI.ViewModels
// {
//     public class HistoryVM
//     {
//         private readonly IRestService _restService;
//         private readonly IMapper _mapper;


//         public ObservableCollection<Video> historyItems { get; set; } = new ObservableCollection<Video>();
//         public string SearchTerm { get; set; } = string.Empty;
//         private User _user { get; set; }

//         public HistoryVM(IRestService restService, IMapper mapper)
//         {
//             _restService = restService;
//             _mapper = mapper;
//         }

//         /// <summary>
//         /// Populates the user history
//         /// </summary>
//         /// <param name="user"></param>
//         /// <returns></returns>
//         public async Task Populate(UserLoginReturn user)
//         {

//             _user = _mapper.Map<User>(user);
//             string getUrl = $"/history/{_user.Id}";
//             var videos = await _restService.GetAsync<List<Video>>(getUrl);
//             foreach (var video in videos)
//             {
//                 video.ImagePath = _restService.GetImageUrl(video.ImagePath);
//             }
//             historyItems = new ObservableCollection<Video>(videos);
//         }

//         /// <summary>
//         /// Deletes an item from the user history
//         /// </summary>
//         /// <param name="video"></param>
//         /// <returns></returns>
//         public async Task DeleteItemAsync(Video video)
//         {
//             string deleteUrl = $"/history/{video.Id}";
//             try
//             {
//                 video.IsDeleting = true;
//                 await Task.Delay(200);
//                 historyItems.Remove(video);
//                 await _restService.DeleteAsync(deleteUrl);
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine(ex.Message);
//             }

//         }

//         public void HandleSubmit()
//         {
//             SearchTerm = SearchTerm?.Trim() ?? "";
//             HandleSearch();
//         }

//         public void HandleKeyInput(KeyboardEventArgs e)
//         {
//             if (e.Key == "Enter") HandleSearch();
//         }

//         public void HandleSearch()
//         {
//             FilterVideos(SearchTerm);
//         }

//         /// <summary>
//         /// When the user uses the searchbar, this method filters
//         /// all the items to show matches
//         /// </summary>
//         /// <param name="searchTerm"></param>
//         private void FilterVideos(string searchTerm)
//         {
//             //If the user empties the searchbar, the items gets refilled else it filters
//             if (string.IsNullOrEmpty(searchTerm))
//             {
//                 historyItems = new ObservableCollection<Video>(historyItems);
//             }
//             else
//             {
//                 var filteredList = historyItems
//                     .Where(x => x.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
//                     .ToList();
//                 historyItems = new ObservableCollection<Video>(filteredList);
//             }
//         }
//     }
// }
