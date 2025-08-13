using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MoltenCore.Web.UI.Components.Modals
{
    public class BaseModal : BaseComponent
    {
        public ModalView Modal { get; set; }
        public async Task Show()
        {
            await Modal.Show();
        } 

        public async Task Hide()
        {
            await Modal.Hide();
        }

        public async Task UpdateUI()
        {
            await InvokeAsync(async () => { StateHasChanged(); await Task.Delay(1); });
        }
    }

    public class BaseModalComponent : ComponentBase
    {
        [Inject] public IJSRuntime JS { get; set; }
        public async Task UpdateUI(int delay = 1)
        {
            await InvokeAsync(async () => { StateHasChanged();});
            await Task.Delay(delay);
            if (JS == null) { return; }
            Task.Run(async delegate { await JS.InvokeVoidAsync("contentChanged", null); });
        }
    }
}
