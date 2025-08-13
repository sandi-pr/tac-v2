using MoltenCore.Mobile.UI.ViewModels;
using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MoltenCore.Mobile.UI.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ListingPage : BasePage
    {
        public ListingPage(string context)
        {
            InitializeComponent();
            BindingContext = new ListingViewModel(this, context);
            ListControl.BindingContext = BindingContext;
        }

        public ListingPage(string context, string parentId, string parentType)
        {
            InitializeComponent();
            BindingContext = new ListingViewModel(this, context, parentId, parentType);
            ListControl.BindingContext = BindingContext;
        }

        private void ListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            (BindingContext as ListingViewModel).ItemSelected((sender as ListView ).SelectedItem as MoltenCore.Data.DTO.Mobile.UI.ListingItem);
            if (sender is ListView lv) lv.SelectedItem = null;
        }

        private void ListView_Scrolled(object sender, ScrolledEventArgs e)
        {
            (BindingContext as ListingViewModel).Scrolled();
        }

        private void ListView_ItemAppearing(object sender, ItemVisibilityEventArgs e)
        {
            (BindingContext as ListingViewModel).ItemAppearing(e.ItemIndex);
        }
    }
}