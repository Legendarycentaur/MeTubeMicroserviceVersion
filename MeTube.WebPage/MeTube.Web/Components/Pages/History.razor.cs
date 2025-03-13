using Microsoft.AspNetCore.Components;
using MeTube.Web.ViewModels;
using System.Threading.Tasks;

namespace MeTube.Web.Components.Pages
{
    public partial class History : ComponentBase
    {
        [Inject] private HistoryVM vm { get; set; } = default!;

        protected override async Task OnInitializedAsync()
        {
            await vm.Populate(1); // Placeholder för userId
        }
    }
}




