using System;
using MeTube.Web.Entities;
using MeTube.Web.Services.IServices;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MeTube.Web.ViewModels{

    public class LoginVM 
    {
        public string? _email { get; set; }
        public string? _password { get; set; }
        public string? _errormessage { get; set; }
        private readonly IRestService _restService;
        private NavigationManager Navigation;
        public LoginVM(IRestService restService, NavigationManager navigation)
        {
            _restService = restService;
            Navigation = navigation;
        }
        public async Task LoginUser() //method that logs in user using the loginController in API
        {
            _errormessage = string.Empty;
            if (string.IsNullOrEmpty(_email) || string.IsNullOrEmpty(_password)){
                _errormessage = "Valid Fields Required";
                return;
            }
            User user = new User { Email = _email, Password = _password};
            var result = await _restService.PostAsync("auth", user);
            System.Console.WriteLine("Result: " + result.ToString());
            if ((int)result.StatusCode == 200)
            {
                Navigation.NavigateTo("/", forceLoad:true);
            }
            else if ((int)result.StatusCode == 404)
            {
                _errormessage = "User Not found";
            }
            else if ((int)result.StatusCode == 400)
            {
                _errormessage = "Valid Fields Required";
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