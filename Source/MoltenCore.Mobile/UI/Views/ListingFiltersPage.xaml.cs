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
    public partial class ListingFiltersPage : BasePage
    {
        public ListingFiltersPage(ListingViewModelContext context, Action finish)
        {
            InitializeComponent();
            BindingContext = new ListingFiltersViewModel(this, context, finish);
        }
    }
}