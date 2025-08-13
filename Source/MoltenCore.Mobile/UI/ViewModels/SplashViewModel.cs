using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using MoltenCore.Mobile.UI.Views;
using System.Text;
using System.Threading.Tasks;
using MoltenCore.Mobile.Session;
using MoltenCore.Mobile.Network;
using MoltenCore.Mobile.Network.Services;
using Xamarin.Forms;
using MoltenCore.Mobile.Core.UI;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class SplashViewModel : BasePageViewModel
    {
        Func<Xamarin.Forms.Page> PageMethod;
        public SplashViewModel(SplashPage page, Func<Xamarin.Forms.Page> pageMethod) : base(page)
        {
            PageMethod = pageMethod;
        }

        public async Task Launched()
        {
            var core = new CoreClient();
            await core.UpdateTheme();
            await Task.Delay(2000);
            CoreUIApp.Current.MainPage = PageMethod();
        }
    }
}
