using Microsoft.AspNetCore.Components;
using MeTube.Web.ViewModels;
using System.Threading.Tasks;
using MeTube.Web.Services.IServices;

namespace MeTube.Web.Components.Pages


{
    public partial class History
  {

      private readonly ILoginService _loginService;
      
      public History( ILoginService loginService) 
      {
          _loginService = loginService;
      }

 
   
    protected override async Task OnInitializedAsync()
    {
        vm.OnChange += StateHasChanged;
        
        await _loginService.CheckForExistingUser();
        var user = await _loginService.GetAuthenticatedUser();
        
        if (user != null && user.Id > 0)
        {
            Console.WriteLine($"User authenticated: {user.Id}");
            await vm.Populate(user.Id);
        }
        else
        {
            Console.WriteLine("No authenticated user found.");
        }
         
    }

  }


}





