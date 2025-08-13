using MoltenCore.Data.DTO.Users;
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
    public partial class ProfilePage : BasePage
    {
        public ProfilePage(User user)
        {
            InitializeComponent();
            BindingContext = new ProfileViewModel(this, user);
        }

        public bool ShowHideButton
        {
            get
            {
                return true;
            }
        }
    }
}