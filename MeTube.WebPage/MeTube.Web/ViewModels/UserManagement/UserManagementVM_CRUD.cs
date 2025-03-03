// using MeTube.Entity.DTOs;
// using Microsoft.AspNetCore.Components;
// using System.Collections.ObjectModel;
// using System.Net;
// using Blazorise.States;
// using MeTube.Entity.Entities;
// using Microsoft.AspNetCore.Components.Forms;
// using System.Text.RegularExpressions;

// namespace MeTube.UI.ViewModels.UserManagement
// {
//     public partial class UserManagementVM : ComponentBase
//     {
//        /// <summary>
//        /// Updates the role of a user and then sends the whole
//        /// user with all the updates to the database
//        /// </summary>
//        /// <param name="item"></param>
//        /// <returns></returns>
//         public async Task UpdateUser(User item)
//         {
//             if (Role == null) return;
//             string putUrl = $"https://localhost:5001/user";
//             item.RoleId = int.Parse(Role);
//             await _restService.PutAsync(putUrl, item);
//             await GetUsers();
//         }
//         /// <summary>
//         /// Deletes a user
//         /// </summary>
//         /// <param name="user"></param>
//         /// <returns></returns>
//         public async Task DeleteUser(User user)
//         {
//             string deleteUrl = $"https://localhost:5001/user/{user.Id}";
//             await _restService.DeleteAsync(deleteUrl);
//             await GetUsers();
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
//             FilteredList = new ObservableCollection<User>(_users);
//         }

//         /// <summary>
//         /// Handles form submission for creating a user
//         /// </summary>
//         /// <returns></returns>
//         public async Task CreateUser()
//         {                 
//             try
//             {
//                 //If email is in correct format the user is sent to be created in the database
//                 if (emailRegex.IsMatch(Email))
//                 {
//                     User user = new User(Email, Password, int.Parse(Role));
//                     string postUrl = $"https://localhost:5001/user/create";

//                     var response = await _restService.PostAsync(postUrl, user);
//                     if (response.StatusCode == HttpStatusCode.OK)
//                     {
//                         Error = false;
//                         await GetUsers();
//                     }
//                 }
//                 else
//                 {
//                     Error = true;
//                 }
//             }
//             catch (Exception)
//             {
//                 Error = true;

//             }
//             finally
//             {
//                 ShowMessage = true;
//             }
//         }

//         /// <summary>
//         /// Loads the list of genres from the API
//         /// </summary>
//         /// <returns></returns>
//         public async Task GetRoles()
//         {
//             string getUrl = $"role";
//             Roles = new ObservableCollection<Role>(await _restService.GetAsync<List<Role>>(getUrl));
//         }
//     }
// }
