using MoltenCore.Data.DTO.Mobile;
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
    public partial class PlatformsPage : BasePage
    {
        public PlatformsPage()
        {
            InitializeComponent();
            BindingContext = new PlatformsViewModel(this);
        }

        private void ListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if(e.SelectedItem != null)
            {
                (BindingContext as PlatformsViewModel).Selected(e.SelectedItem as Platform);
                (sender as ListView).SelectedItem = null;
            }
        }
    }
}