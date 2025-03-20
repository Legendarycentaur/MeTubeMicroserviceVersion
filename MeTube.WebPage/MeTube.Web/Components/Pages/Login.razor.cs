using AutoMapper;
using MeTube.Web.Services.IServices;
using MeTube.Web.ViewModels;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Security.Claims;
namespace MeTube.Web.Components.Pages
{
    public partial class Login
    {
        LoginVM vm { get; set; }
        ILoginService _loginService;


        public string user;

        public Login(LoginVM viewmodel, ILoginService loginService)
        {
            vm = viewmodel;
            _loginService = loginService;
        }
        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                _loginService.CheckForExistingUser(); //logsin user if token is present in browserstorage
            }
            return base.OnAfterRenderAsync(firstRender);
        }
    }
}