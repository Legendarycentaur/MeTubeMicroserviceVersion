// using MeTube.Entity.Entities;
// using Microsoft.AspNetCore.Components;
// using Microsoft.AspNetCore.Components.Web;

// namespace MeTube.UI.ViewModels.UserHistory
// {
//     public partial class UserHistoryVM : ComponentBase
//     {
//         public void HandleKeyInput(KeyboardEventArgs e, string searchTerm)
//         {
//             if (e.Key == "Enter") HandleSearch(searchTerm);
//         }

//         public void HandleSearch(string searchTerm)
//         {
//              FilterVideos(searchTerm);
//         }

//         public void HandleSubmit(string searchTerm)
//         {
//             searchTerm = searchTerm?.Trim() ?? "";
//             HandleSearch(searchTerm);
//         }

//         //Toggles whether the 'Create User' form is showing or not
//         public async void ToggleForm(User? user = null)
//         {
//             UserOfFocus = user;
//             ShowForm = !ShowForm;
//             ShowMessage = false;
//             await GetVideos();
//         }
//         public async Task ToggleCollapse(User item)
//         {
//             foreach (var user in Users)
//             {
//                 if (user != item) user.IsCollapsed = true;
//             }

//             await OnUsersUpdated.InvokeAsync();
//             item.IsCollapsed = !item.IsCollapsed;
//             await GetHistory(item.Id);
//         }
//     }
// }
