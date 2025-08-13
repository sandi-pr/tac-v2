using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI
{
    public class BaseShell : Xamarin.Forms.Shell
    {
        public BaseShell()
        {
           
        }

        public string LastRoute { get; set; }

        protected override void OnNavigating(ShellNavigatingEventArgs args)
        {
            var to = args.Target.Location.ToString();
            LastRoute = to;
            base.OnNavigating(args);
        }

        protected override void OnNavigated(ShellNavigatedEventArgs args)
        {
            var to = args.Current.Location.ToString();
            LastRoute = to;
            ManageBackStack();
            base.OnNavigated(args);
        }

        public List<string> Backstack = new List<string>();
        public void ManageBackStack()
        {
            var current = LastRoute;
            if (Backstack.Count > 1)
            {
                if (Backstack[Backstack.Count - 2] == current)// user went back
                {
                    Backstack = Backstack.Take(Backstack.Count - 1).ToList();
                    return;
                }
            }
            Backstack.Add(current);
        }

        public async Task<bool> GoBack()
        {
            if (Backstack.Count > 1)
            {
                var path = Backstack[Backstack.Count - 2];
                Backstack = Backstack.Take(Backstack.Count - 1).ToList();
                await GoToAsync(path);
                return true;
            }
            return false;
        }

        public Page CurrentPage
        {
            get
            {
                var page = CurrentItem.CurrentItem as ShellSection;
                return ((IShellSectionController)page).PresentedPage;
            }
        }

    }

}
