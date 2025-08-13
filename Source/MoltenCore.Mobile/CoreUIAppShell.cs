using MoltenCore.Mobile.UI.ViewModels;
using MoltenCore.Mobile.UI.Views;
using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI
{
    public class CoreUIAppShell : BaseShell
    {
        protected override void OnChildAdded(Element child)
        {
            base.OnChildAdded(child);
        }

        protected override void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            base.OnPropertyChanged(propertyName);
            if (propertyName == "FlyoutHeaderTemplate")
            {
                if (BindingContext != null)
                {
                    (BindingContext as AppShellViewModel).HotReloaded();
                }
            }
        }

        public Dictionary<string, string> DetailsContexts = new Dictionary<string, string>();

        protected override void OnNavigating(ShellNavigatingEventArgs args)
        {
            var to = args.Target.Location.ToString();
            if (to.StartsWith("//") && to.Contains("/details?id="))
            {
                var type = args.Target.Location.ToString().Split(new string[] { "/details?id=" }, StringSplitOptions.RemoveEmptyEntries).First().Replace("//", "");
                DetailsContexts[type] = to.Split(new string[] { "?id=" }, StringSplitOptions.RemoveEmptyEntries).Last();
            }
            LastRoute = to;
            base.OnNavigating(args);
        }

        protected override void OnNavigated(ShellNavigatedEventArgs args)
        {
            var to = args.Current.Location.ToString();
            if (to.StartsWith("//") && to.Contains("/details?id="))
            {
                var type = args.Current.Location.ToString().Split(new string[] { "/details?id=" }, StringSplitOptions.RemoveEmptyEntries).First().Replace("//", "");
                DetailsContexts[type] = to.Split(new string[] { "?id=" }, StringSplitOptions.RemoveEmptyEntries).Last();
            }
            LastRoute = to;

            if (CurrentPage is IDetailsSubPage)
            {
                var sp = (CurrentPage as IDetailsSubPage);
                var type = to.Split(new string[] { "/details" }, StringSplitOptions.RemoveEmptyEntries).First().Replace("//", "");
                if (DetailsContexts.ContainsKey(type))
                {
                    if (DetailsContexts.ContainsKey(type))
                    {
                        sp.RecieveId(DetailsContexts[type], type);
                    }
                }
            }
            base.OnNavigated(args);
        }

    }

}
