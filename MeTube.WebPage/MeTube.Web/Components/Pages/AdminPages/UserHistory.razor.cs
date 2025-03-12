using MeTube.Web.Services.IServices;

namespace MeTube.Web.Components.Pages.AdminPages
{
    public partial class UserHistory
    {
        ILoginService _loginService;
        public string SearchTerm { get; set; } = string.Empty;

        public UserHistory(ILoginService loginService)
        {
            _loginService = loginService;
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await Task.WhenAll(vm.GetUsers(), _loginService.CheckForExistingUser());
                await vm.IsUserAdmin();
                StateHasChanged();
                await vm.GetVideos();
            }
        }
    }
}