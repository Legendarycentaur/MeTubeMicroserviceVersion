
using MeTube.Web.Entities;
using Microsoft.AspNetCore.Components;
using System.Collections.ObjectModel;

namespace MeTube.UI.ViewModels.UserHistory
{
    public partial class UserHistoryVM : ComponentBase
    {

        /// <summary>
        /// Deletes a video from a users history
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task DeleteHistory(Video? video, User? user)
        {
            if (video == null || user == null) return;
            string deleteUrl = $"history/{user.Id}/{video.Id}";
            await _restService.DeleteAsync(deleteUrl);
            await GetHistory(user.Id);
        }

        /// <summary>
        /// Clears the history of a user
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task ClearHistory(User user)
        {
            string deleteUrl = $"history/clear?userId={user.Id}";
            await _restService.DeleteAsync(deleteUrl);
            await GetHistory(user.Id);
        }

        /// <summary>
        /// Gets the history for a specific user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task GetHistory(int userId)
        {
            string getUrl = $"history/{userId}";
            List<int> videoIds = await _restService.GetAsync<List<int>>(getUrl);
            if (videoIds == null){
                UserItems = new ObservableCollection<Video>();
                return;
            }
            var videoData = await _restService.PostAsync("videos/getvideometadata", videoIds);
            if (videoData is null) return;
            List<Video> videos = await videoData.Content.ReadFromJsonAsync<List<Video>>();
           
            foreach (var video in videos)
            {
                video.ImagePath = basevideourl + $"/streamImage/{video.Id}";
            }
            UserItems = new ObservableCollection<Video>(videos);

        }

        /// <summary>
        /// Loads the list of users from the API
        /// </summary>
        /// <returns></returns>
        public async Task GetUsers()
        {
            string getUrl = $"users/getusers";
            List<AuthenticatedUser> userDTOs = await _restService.GetAsync<List<AuthenticatedUser>>(getUrl);
            _users = _mapper.Map<List<User>>(userDTOs);
            Users = new ObservableCollection<User>(_users);
        }

        /// <summary>
        /// Loads the list of videos from the API
        /// </summary>
        /// <returns></returns>
        public async Task GetVideos()
        {
            string getUrl = "videos/getallvideos";
            List<Video> videos = await _restService.GetAsync<List<Video>>(getUrl);

            if (videos != null)
            {
                foreach (var video in videos)
                {
                    video.ImagePath = basevideourl + $"/streamImage/{video.Id}";
                }
                Videos = new ObservableCollection<Video>(videos);

            }
        }
    }
}
