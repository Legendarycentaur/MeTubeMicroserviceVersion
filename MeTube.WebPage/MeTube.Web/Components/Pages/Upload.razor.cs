
using MeTube.Web.Services.IServices;

namespace MeTube.Web.Components.Pages
{
    public partial class Upload
    {
        private readonly ILoginService _loginService;

        public Upload(ILoginService loginService) 
        {
            _loginService = loginService;
        } 
        protected override async Task OnInitializedAsync()
        {
            await ViewModel.LoadGenresAsync();
        }

        
        protected override  Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                _loginService.CheckForExistingUser();
            }
            return base.OnAfterRenderAsync(firstRender);
        } 
    }
}