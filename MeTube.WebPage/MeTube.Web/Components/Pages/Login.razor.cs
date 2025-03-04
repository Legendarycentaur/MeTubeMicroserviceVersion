using AutoMapper;
using MeTube.Web.ViewModels;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Security.Claims;
namespace MeTube.Web.Components.Pages
{
    public partial class Login
    {
        ViewModels.LoginVM vm { get; set; }


        public string user;

        public Login(LoginVM viewmodel)
        {
            vm = viewmodel;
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