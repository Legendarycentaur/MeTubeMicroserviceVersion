// using MeTube.Entity.DTOs;
// using Microsoft.AspNetCore.Components;
// using System.Collections.ObjectModel;
// using MeTube.Entity.Entities;

// namespace MeTube.UI.ViewModels.UserHistory
// {
//     public partial class UserHistoryVM : ComponentBase
//     {
      
//         /// <summary>
//         /// Deletes a video from a users history
//         /// </summary>
//         /// <param name="user"></param>
//         /// <returns></returns>
//         public async Task DeleteHistory(Video? video, User? user)
//         {
//             if (video == null || user == null) return; 
//             string deleteUrl = $"https://localhost:5001/history?userId={user.Id}&videoId={video.Id}";
//             await _restService.DeleteAsync(deleteUrl);
//             await GetHistory(user.Id);
//         }

//         /// <summary>
//         /// Clears the history of a user
//         /// </summary>
//         /// <param name="user"></param>
//         /// <returns></returns>
//         public async Task ClearHistory(User user)
//         {
//             string deleteUrl = $"https://localhost:5001/history/clear?userId={user.Id}";
//             await _restService.DeleteAsync(deleteUrl);
//             await GetHistory(user.Id);
//         }

//         /// <summary>
//         /// Gets the history for a specific user
//         /// </summary>
//         /// <param name="userId"></param>
//         /// <returns></returns>
//         public async Task GetHistory(int userId)
//         {
//             string getUrl = $"https://localhost:5001/history/{userId}";
//             List<Video> videos = await _restService.GetAsync<List<Video>>(getUrl);
//             foreach (var video in videos)
//             {
//                 video.ImagePath = _restService.GetImageUrl(video.ImagePath);
//             }
//             UserItems = new ObservableCollection<Video>(videos);
//             await OnUsersUpdated.InvokeAsync();
//         }

//         /// <summary>
//         /// Loads the list of users from the API
//         /// </summary>
//         /// <returns></returns>
//         public async Task GetUsers()
//         {
//             string getUrl = $"https://localhost:5001/user/getusers";
//             List<UserDTO> userDTOs = await _restService.GetAsync<List<UserDTO>>(getUrl);
//             _users = _mapper.Map<List<User>>(userDTOs);
//             Users = new ObservableCollection<User>(_users);
//             await OnUsersUpdated.InvokeAsync();
//         }

//         /// <summary>
//         /// Loads the list of videos from the API
//         /// </summary>
//         /// <returns></returns>
//         public async Task GetVideos()
//         {
//             string getUrl = "https://localhost:5001/video";
//             List<Video> videos = await _restService.GetAsync<List<Video>>(getUrl);
//             if(videos != null)
//             {
//                 foreach (var video in videos)
//                 {
//                     video.ImagePath = _restService.GetImageUrl(video.ImagePath);
//                 }
//                 Videos = new ObservableCollection<Video>(videos);
                
//             }
//         }
//     }
// }
