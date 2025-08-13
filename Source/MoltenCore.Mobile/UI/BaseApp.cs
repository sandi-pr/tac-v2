using MoltenCore.Mobile.Session;
using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI
{
    public class BaseApp : Xamarin.Forms.Application
    {
        public Type MainApplicationRoot { get; set; }
        public DateTime SessionStarted = DateTime.Now;
        public static int Touches { get; internal set; }

        public BaseApp(string ApiUrl)
        {
            MobileSession.ApiUrl = ApiUrl;
            MobileSession.AppName = this.GetType().Assembly.GetName().Name;
            MobileSession.Current.Init();
            var types = BasePage.PageMeta();

            Sharpnado.Tabs.Initializer.Initialize(false, false);
            Sharpnado.Shades.Initializer.Initialize(loggerEnable: false);
        }

        protected override void OnStart()
        {
            MobileSession.Current.OnStart();
        }

        protected override void OnSleep()
        {
            MobileSession.Current.OnSleep();
            MobileSession.Current.CompletedAppSession(DateTime.Now - SessionStarted, Touches);
        }

        protected override void OnResume()
        {
            Touches = 0;
            SessionStarted = DateTime.Now;
            MobileSession.Current.OnResume();
        }
    }
}
