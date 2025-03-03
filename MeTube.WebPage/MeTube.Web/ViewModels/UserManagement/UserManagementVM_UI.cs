// using MeTube.Entity.Entities;
// using Microsoft.AspNetCore.Components;
// using Microsoft.AspNetCore.Components.Web;

// namespace MeTube.UI.ViewModels.UserManagement
// {
//     public partial class UserManagementVM : ComponentBase
//     {
//         public void HandleKeyInput(KeyboardEventArgs e, string searchTerm)
//         {
//             if (e.Key == "Enter") HandleSearch(searchTerm);
//         }

//         /// <summary>
//         /// When user uses submit or search button,
//         /// the users are being filtered§
//         /// </summary>
//         /// <param name="searchTerm"></param>
//         public async void HandleSearch(string searchTerm)
//         {
//             await FilterVideos(searchTerm);
//         }

//         /// <summary>
//         /// Method that handles Submit or rather "Enter" 
//         /// </summary>
//         /// <param name="searchTerm"></param>
//         public void HandleSubmit(string searchTerm)
//         {
//             searchTerm = searchTerm?.Trim() ?? "";
//             HandleSearch(searchTerm);
//         }

//         /// <summary>
//         /// Method that handles inputs into the email field
//         /// </summary>
//         /// <param name="e"></param>
//         /// <param name="item"></param>
//         public void HandleEmailChange(ChangeEventArgs e, User item)
//         {
//             if (!string.IsNullOrEmpty(e.Value.ToString()))
//                 item.Email = e.Value.ToString();
//         }

//         /// <summary>
//         /// Method that handles inputs into the password field
//         /// </summary>
//         /// <param name="e"></param>
//         /// <param name="item"></param>
//         public void HandlePasswordChange(ChangeEventArgs e, User item)
//         {
//             if (!string.IsNullOrEmpty(e.Value.ToString()))
//                 item.Password = e.Value.ToString();
//         }

//         //Toggles whether the 'Create User' form is showing or not
//         public void ToggleForm()
//         {
//             ShowForm = !ShowForm;
//         }

//         //Toggles whether the bottom section of a card is shown or not
//         public void ToggleCollapse(User item)
//         {
//             item.IsCollapsed = !item.IsCollapsed;
//         }

//         //Toggles whether the fields can be edit or not
//         public void ToggleEdit(User item, char field)
//         {
//             var key = (item.Id, field);
//             if (editStates.ContainsKey(key))
//             {
//                 editStates[key] = !editStates[key];
//             }
//             else
//                 editStates[key] = true;
//         }
//     }
// }
