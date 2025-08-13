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
    public partial class LoginPage : BasePage
    {
        public LoginPage(bool platformSwitcher = false, bool multiTenant = false, Color? color = null)
        {
            try
            {
                BindingContext = new LoginViewModel(this, platformSwitcher, multiTenant, color);
                InitializeComponent();
            }
            catch(Exception e)
            {

            }
        }
    }
}