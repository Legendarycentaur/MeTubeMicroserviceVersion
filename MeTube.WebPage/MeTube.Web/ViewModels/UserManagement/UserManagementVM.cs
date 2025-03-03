// using System.Collections.ObjectModel;
// using System.Text.RegularExpressions;
// using AutoMapper;
// using MeTube.Entity.DTOs;
// using MeTube.Entity.Entities;
// using MeTube.UI.Services;
// using Microsoft.AspNetCore.Components;
// using Microsoft.AspNetCore.Components.Web;
// using Microsoft.AspNetCore.Mvc;

// namespace MeTube.UI.ViewModels.UserManagement
// {
//     public partial class UserManagementVM : ComponentBase
//     {
//         private readonly IRestService _restService;
//         private readonly IMapper _mapper;
//         private readonly ILoginService _loginService;
//         public bool ShowForm { get; set; } = false;
//         public string Email { get; set; }
//         public string Password { get; set; }
//         public string Role { get; set; }
//         public bool IsAdmin { get; set; }
//         public bool ShowMessage { get; set; }
//         public bool Error { get; set; }

//         public ObservableCollection<User> FilteredList { get; set; } = new();

//         public ObservableCollection<Role> Roles { get; set; } = new();

//         private List<User> _users = new();
//         private Dictionary<(int, char), bool> editStates = new();
//         private Regex emailRegex= new(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");


//         [Parameter] public EventCallback OnUsersUpdated { get; set; }
//         public UserManagementVM(IRestService restService, IMapper mapper, ILoginService loginService)
//         {
//             _restService = restService;
//             _mapper = mapper;
//             _loginService = loginService;
//         }

//         public bool IsEditing(User item, char field) => editStates.ContainsKey((item.Id, field)) && editStates[(item.Id, field)];

//         private async Task FilterVideos(string searchTerm)
//         {

//                 if (string.IsNullOrEmpty(searchTerm))
//                 {
//                     FilteredList = new ObservableCollection<User>(_users);
//                 }
//                 else
//                 {
//                     var filter = _users
//                         .Where(x => x.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
//                         .ToList();
//                     FilteredList = new ObservableCollection<User>(filter);
//                 }
            
//         }

//         /// <summary>
//         /// Returns whether the logged in user is an Admin or not.
//         /// This with purpose to only show the UI for admins
//         /// </summary>
//         /// <returns></returns>
//         public async Task IsUserAdmin()
//         {
//             var user = await _loginService.GetAuthenticatedUser();
//             if (user == null) return;
//             IsAdmin = user.RoleId is 1;
//         }


//     }
// }
