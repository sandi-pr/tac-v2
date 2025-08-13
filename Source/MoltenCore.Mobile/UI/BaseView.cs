using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI
{
    public class BaseView : ContentView
    {
        internal static void OnAppearing()
        {
            throw new NotImplementedException();
        }
    }

    public class BaseButton : Button
    {
        protected override void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            base.OnPropertyChanged(propertyName);
            
        }
    }

    public class BaseListView : ListView
    {
        protected override void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            base.OnPropertyChanged(propertyName);
            if(propertyName == nameof(SelectedItem))
            {
                if(SelectedItem != null)
                {

                }
            }            
        }
    }
}
