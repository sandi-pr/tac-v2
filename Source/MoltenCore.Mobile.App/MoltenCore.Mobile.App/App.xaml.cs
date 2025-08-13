using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using MoltenCore.Mobile.Session;
using System.Threading.Tasks;
using MoltenCore.Mobile.UI;
using MoltenCore.Mobile.UI.Views;
using MoltenCore.Mobile.UI;
using MoltenCore.Mobile.Core.UI;
using MoltenCore.Mobile.Core.UI.Models;

namespace MoltenCore.Mobile.App
{
    public partial class App : CoreUIApp
    {

        // public App() : base("https://coredev.moltenmouse.uk")
        //public App() : base("https://moltenmouse-portal.conveyor.cloud")
      //  public App() : base("https://portal.clickride.app")
        public App() : base("https://omnicient.zway.online")
        {
            InitializeComponent();
            MainPage = new SplashPage(delegate {
                if (MobileSession.Current.IsLoggedIn)
                {
                    MobileSession.ApiUrl = Storage.Current.CurrentPlatform.BaseUrl;
                    return new AppShell();
                }
                else
                {
                    return new NavigationPage(new LoginPage());
                }
            });
        }

        
        protected override void OnStart()
        {
            base.OnStart();
        }

        protected override void OnSleep()
        {
            base.OnSleep();
        }
        
        protected override void OnResume()
        {
            base.OnResume();
        }
    }
}
