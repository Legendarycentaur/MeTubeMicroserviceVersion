using System;
using System.Net;
using System.Text.RegularExpressions;
using MeTube.Web.Entities;
using MeTube.Web.Services.IServices;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MeTube.Web.ViewModels
{

    public class LoginVM
    {
        public string? _email { get; set; }
        public string? _password { get; set; }
        public string? _errormessage { get; set; }
        private readonly IRestService _restService;
        private readonly ILoginService _loginService;
        private NavigationManager Navigation;
        public LoginVM(IRestService restService, ILoginService loginService, NavigationManager navigation)
        {
            _restService = restService;
            Navigation = navigation;
            _loginService = loginService;
        }

        public bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
        }
        public async Task LoginUser() //method that logs in user using the loginController in API
        {
            _errormessage = string.Empty;
            if (string.IsNullOrEmpty(_email) || string.IsNullOrEmpty(_password))
            {
                _errormessage = "Valid Fields Required";
                return;
            }
            else if (!IsValidEmail(_email))
            {
                _errormessage = "Valid Email Required";
                return;
            }
            BasicUserIdentifier user = BasicUserIdentifier.Create(_email, _password);

            var result = await _loginService.PostLogin(user);
            // var result = await _restService.PostAsync("auth", user);

            if (result == HttpStatusCode.OK)
            {
                Navigation.NavigateTo("/", forceLoad: true);
            }
            else if (result == HttpStatusCode.Unauthorized)
            {
                _errormessage = "Invalid Credentials";
            }
            else
            {
                _errormessage = "Internal Server error";
            }
        }
        // public async Task LogoutUser() // used for login out user and thus deleting the token from the browser storage
        // {
        //     await _loginService.LogoutUser();
        // }

        // public async Task CreateUser(){ // used for creating a user when the signup is used. 
        //      if (!string.IsNullOrEmpty(_email) && !string.IsNullOrEmpty(_password)) 
        //      {
        //         int result = await _loginService.PostCreateUser(new LoginUser(){Email = _email, Password = _password});
        //         if(result == 200){
        //             await LoginUser();
        //         }
        //         else if(result == 400){
        //             _errormessage = "User already exists";
        //         }
        //         else{
        //             _errormessage = "Internal server error";
        //         }
        //      }
        // }
    }
}