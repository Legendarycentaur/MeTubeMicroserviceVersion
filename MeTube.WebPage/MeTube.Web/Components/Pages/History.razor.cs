using Microsoft.AspNetCore.Components;
using MeTube.Web.ViewModels;
using System.Threading.Tasks;
using MeTube.Web.Services.IServices;

namespace MeTube.Web.Components.Pages
{
    public partial class History
  {

      ILoginService _loginService;
      public History( ILoginService loginService) 
      {
          _loginService = loginService;
      }

      protected override async Task OnAfterRenderAsync(bool firstRender)
      {
          if (firstRender)
          {
              await _loginService.CheckForExistingUser();
              var user = await _loginService.GetAuthenticatedUser();
              await vm.Populate(user.Id);
              StateHasChanged();
          }

      }
  }
}




