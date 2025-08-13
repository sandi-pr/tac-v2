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
    public partial class LoginPasswordPage : BasePage
    {
        public LoginPasswordPage(TaskCompletionSource<string> complete)
        {
            InitializeComponent();
            BindingContext = new PasswordRequestViewModel(this, complete);
            Focus();
        }

        public void Focus()
        {
            PasswordEntry.Focus();
        }
        public class PasswordRequestViewModel : BasePageViewModel
        {
            public Command OkCommand { get; set; }
            public Command CancelCommand { get; set; }
            TaskCompletionSource<string> Complete;
            public string Password { get; set; }
            public PasswordRequestViewModel(LoginPasswordPage page, TaskCompletionSource<string> complete) : base(page)
            {
                Complete = complete;
                OkCommand = new Command(async () => {
                    await Page.Navigation.PopModalAsync();
                    Complete.SetResult(Password);
                });
                CancelCommand = new Command(async () => {
                    await Page.Navigation.PopModalAsync();
                    Complete.SetResult(null);
                });
            }
        }
    }
}