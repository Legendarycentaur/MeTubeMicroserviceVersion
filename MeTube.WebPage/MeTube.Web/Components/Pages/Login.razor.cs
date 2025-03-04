using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using MeTube.Web.ViewModels;

namespace MeTube.Web.Components.Pages
{
    public partial class Login
    {
        ViewModels.LoginVM vm { get; set; }


        public string user;

        public Login(LoginVM viewmodel/*, CustomAuthenticationService AuthService*/)
        {
            vm = viewmodel;
            //_authService = AuthService;
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            // if (firstRender)
            // {
            //     await _userService.CheckForExistingUser(); //logsin user if token is present in browserstorage
            // }
        }
    }
}