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
    public partial class SplashPage : BasePage
    {
        public SplashPage(Func<Page> page)
        {
            InitializeComponent();
            BindingContext = new SplashViewModel(this, page);
        }

        protected override void OnAppearing()
        {
            (BindingContext as SplashViewModel).Launched();
            base.OnAppearing();
        }
    }
}