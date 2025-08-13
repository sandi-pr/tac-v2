using MoltenCore.Data.DTO.Mobile.UI;
using MoltenCore.Mobile.UI.ViewModels;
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
    public partial class ListingSortPage : BasePage
    {
        public ListingSortPage(ListingViewModelContext context, Action finish)
        {
            InitializeComponent();
            BindingContext = new ListingSortViewModel(this, context, finish);
        }

        private void ListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem == null) { return; }
            (BindingContext as ListingSortViewModel).Selected(e.SelectedItem as ListingSortViewModel.SortModel);
            (sender as Xamarin.Forms.ListView).SelectedItem = null;
        }
    }
}