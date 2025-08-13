using MoltenCore.Data.DTO.Mobile.UI;
using MoltenCore.Mobile.UI.ViewModels;
using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using ListView = Xamarin.Forms.ListView;

namespace MoltenCore.Mobile.UI.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CommandPickerPage : BasePage
    {
        public CommandPickerPage(DetailsContext details)
        {
            InitializeComponent();
            BindingContext = new CommandPickerViewModel(this, details);
        }

        public CommandPickerPage(ListingViewModelContext details)
        {
            InitializeComponent();
            BindingContext = new CommandPickerViewModel(this, details);
        }

        private void ListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            var list = (ListView)sender;
            if(e.SelectedItem != null)
            {
                (BindingContext as CommandPickerViewModel).Selected(e.SelectedItem as CommandPickerViewModel.PickerItem);
                list.SelectedItem = null;
            }
        }
    }
}