// using System;
// using CommunityToolkit.Mvvm.ComponentModel;
// using CommunityToolkit.Mvvm.Input;
// using MeTube.Entity.Entities;
// using MeTube.UI.Models;
// using MeTube.UI.Services;
// using Microsoft.AspNetCore.Components;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Mvc.RazorPages;

// namespace MeTube.UI.Components.ViewModels{

//     public class LoginVM 
//     {
//         private ILoginService _loginService;
//         public string? _email { get; set; }
//         public string? _password { get; set; }
//         public string? _errormessage { get; set; }

//         private NavigationManager Navigation;
//         public int result = 0;
//         public LoginVM(ILoginService loginService, NavigationManager navigation)
//         {
//             _loginService = loginService;
//             Navigation = navigation;
//         }
//         public async Task LoginUser() //method that logs in user using the loginController in API
//         {
//             _errormessage = string.Empty;
//             if (!string.IsNullOrEmpty(_email) && !string.IsNullOrEmpty(_password))
//                 result = await _loginService.PostLogin(_email, _password);
//             if (result == 200)
//             {
//                 Navigation.NavigateTo("/", forceLoad:true);
//             }
//             else if (result == 404)
//             {
//                 _errormessage = "User Not found";
//             }
//             else if (result == 400)
//             {
//                 _errormessage = "Valid Fields Required";
//             }
//             else
//             {
//                 _errormessage = "Internal Server error";
//             }
//         }
//         public async Task LogoutUser() // used for login out user and thus deleting the token from the browser storage
//         {
//             await _loginService.LogoutUser();
//         }

//         public async Task CreateUser(){ // used for creating a user when the signup is used. 
//              if (!string.IsNullOrEmpty(_email) && !string.IsNullOrEmpty(_password)) 
//              {
//                 int result = await _loginService.PostCreateUser(new LoginUser(){Email = _email, Password = _password});
//                 if(result == 200){
//                     await LoginUser();
//                 }
//                 else if(result == 400){
//                     _errormessage = "User already exists";
//                 }
//                 else{
//                     _errormessage = "Internal server error";
//                 }
//              }
//         }
//     }
// }