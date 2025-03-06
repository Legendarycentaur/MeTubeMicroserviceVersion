// using System.Net.Http.Json;
// using System.Text.Json.Serialization;
// using System.Text.Json;
// using MeTube.Entity.Entities;
// using MeTube.UI.Services;
// using MeTube.Entity.DTOs;
// using Microsoft.AspNetCore.Components;
// using Microsoft.AspNetCore.Mvc;
// using System.ComponentModel;
// using System.Runtime.CompilerServices;

namespace MeTube.Web.Components.Pages.AdminPages
{
    public partial class UserManagement
    {
        public string SearchTerm { get; set; } = string.Empty;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await Task.WhenAll(vm.GetUsers(), vm.GetRoles());
                // await vm.IsUserAdmin();
                StateHasChanged();
            }
        }
    }
}