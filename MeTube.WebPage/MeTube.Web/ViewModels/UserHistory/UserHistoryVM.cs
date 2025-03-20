using System.Collections.ObjectModel;
using AutoMapper;
using MeTube.Web.Entities;
using MeTube.Web.Services.IServices;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Mvc;

namespace MeTube.UI.ViewModels.UserHistory
{
    public partial class UserHistoryVM : ComponentBase
    {
        private readonly IRestService _restService;
        private readonly IMapper _mapper;
        private readonly ILoginService _loginService;
        private string basevideourl = string.Empty;
        public bool ShowForm { get; set; } = false;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsAdmin { get; set; } 
        public bool ShowMessage { get; set; }
        public User? UserOfFocus { get; set; }

        public ObservableCollection<User> Users { get; set; } = new ObservableCollection<User>();
        public ObservableCollection<Video> Videos { get; set; } = new ObservableCollection<Video>();
        public ObservableCollection<Video> UserItems { get; set; } = new ObservableCollection<Video>();

        private List<User> _users = new List<User>();

        private Dictionary<(int, char), bool> editStates = new Dictionary<(int, char), bool>();

        public UserHistoryVM(IRestService restService, IMapper mapper, ILoginService loginService)
        {
            _restService = restService;
            _mapper = mapper;
            _loginService = loginService;
            basevideourl = Environment.GetEnvironmentVariable("VIDEO_API_URL") ?? throw new Exception("VIDEO_API_URL not set");

        }

        public bool IsEditing(User item, char field) => editStates.ContainsKey((item.Id, field)) && editStates[(item.Id, field)];

        private void FilterVideos(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                Users = new ObservableCollection<User>(_users);
            }
            else
            {
                var filter = _users
                    .Where(x => x.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                Users = new ObservableCollection<User>(filter);
            }
        }

        /// <summary>
        /// Returns whether the logged in user is an Admin or not.
        /// This with purpose to only show the UI for admins
        /// </summary>
        /// <returns></returns>
        public async Task IsUserAdmin()
        {
            System.Console.WriteLine();
            var user = await _loginService.GetAuthenticatedUser();
            if (user == null) return;
            IsAdmin = user.Role == "Admin";
        }


        public async Task AddToHistory(Video video)
        {
            string postUrl = "history/add";
            if (UserOfFocus == null) return;
            History historyEntry = History.Create(UserOfFocus.Id, video.Id);
            await _restService.PostAsync(postUrl, historyEntry);
            ShowMessage = true;
            await GetHistory(UserOfFocus.Id);
        }
    }
}
