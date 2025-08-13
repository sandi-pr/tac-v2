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
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Data.DTO;

namespace MoltenCore.Mobile.UI.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ListPickerPage : BasePage
    {
        public ListPickerPage(MobileFormField field, Action finish)
        {
            InitializeComponent();
            BindingContext = new ListPickerViewModel(this, field, finish);
        }

        public ListPickerPage(SelectionSheetModel model, Action<ListItem> finish)
        {
            InitializeComponent();
            BindingContext = new ListPickerViewModel(this, model, finish);
        }

        private void ListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            (BindingContext as ListPickerViewModel).Selected(e.SelectedItem as ListPickerViewModel.PickerItem);
        }
    }
}