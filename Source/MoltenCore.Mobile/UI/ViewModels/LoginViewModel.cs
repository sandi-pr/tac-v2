using MoltenCore.Mobile.UI;
using System;
using MoltenCore.Mobile.UI.Views;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;
using System.Windows.Input;
using System.Threading.Tasks;
using MoltenCore.Mobile.Session;
using MoltenCore.Mobile.Network.Services;
using MoltenCore.Mobile.Core.UI.Models;
using MoltenCore.Mobile.Core.UI;
using System.Linq;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class LoginViewModel : BasePageViewModel
    {
        public LoginViewModel(LoginPage page, bool platformSwitcher = false, bool multiTenant = false, Color? color = null) : base(page)
        {
            PlatformSwitching = platformSwitcher;
            MultiTenant = multiTenant;
            if (!color.HasValue) { BackgroundColor = ShellTheme.Primary; } else { BackgroundColor = color.Value; }
            Title = "Login";
            LoginClicked = new Command(async () => {
                IsBusy = true;
                await (new CoreClient()).UpdateTheme();

                if(PlatformSwitching)
                {
                    if (Storage.Current.CurrentPlatform != null)
                    {
                        MobileSession.ApiUrl = Storage.Current.CurrentPlatform.BaseUrl;
                    }
                    else
                    {
                        await Alert("Error", "You must select a platform being logging in");
                        IsBusy = false; 
                        return;
                    }
                }

                if(multiTenant)
                {
                    var tenants = await MobileSession.Current.GetTenants(Email);
                    if(tenants != null)
                    {
                        if(tenants.Tenants.Count == 1)
                        {
                            IsBusy = true;
                            var password = await GetPassword();
                            if (password != null)
                            {
                                await DoLogin(Email, password, tenants.Tenants.First().Id);
                                return;
                            }
                        }
                        else
                        {
                            IsBusy = true;
                            var selectedTenant = await SelectionSheet("Select Company", tenants.Tenants.Select(s => s.Name).ToArray());
                            if (selectedTenant != null && selectedTenant != "Cancel")
                            {
                                var index = tenants.Tenants.Select(s => s.Name).ToList().IndexOf(selectedTenant);
                                var tenant = tenants.Tenants[index];

                                var password = await GetPassword();
                                if(password != null)
                                {
                                    await DoLogin(Email, password, tenant.Id);
                                    return;
                                }
                            }
                        }
                    }
                    else
                    {
                        await Alert("Error", "Unable to validate account details.");
                        IsBusy = false; 
                        return;
                    }
                }
                else
                {
                    await DoLogin(Email, Password, null);
                }

                IsBusy = false;
            });
            PlatformsClicked = new Command(async () => {
                Page.Navigation.PushAsync(new PlatformsPage());
            });
        }

        public async Task<bool> DoLogin(string email, string password, string tenant, bool silent = false)
        {
            IsBusy = true;
            var login = await MobileSession.Current.Login(email, password, tenant);
            if (login)
            {
                if(Storage.Current.CurrentPlatform != null)
                {
                    Storage.Current.CurrentPlatform.Email = email;
                    Storage.Current.Save();
                }
                IsBusy = true;
                if(!silent)
                {
                    var save = await Page.Dialogue("Remeber Details?", "Would you like to stay logged in by having the app remember your login details?", "Yes", "No");
                    if (save)
                    {
                        MobileSession.Current.LastUser = email;
                        MobileSession.Current.LastPassword = password;
                        await MobileSession.Current.Save();
                    }
                }

                ShowMainScreen();
                return true;
            }
            else
            {
                if(!silent)
                {
                    await Alert("Login Failed", "Your login was not successful, please try again.");
                }
            }
            IsBusy = false;
            return false;
        }

        public void ShowMainScreen()
        {
            MobileSession.Current.StartHub();
            var mainType = ((BaseApp)(BaseApp.Current)).MainApplicationRoot;
            var page = Activator.CreateInstance(mainType);
            BaseApp.Current.MainPage = page as Page;
        }

        public async Task<string> GetPassword()
        {
            return await Page.RequestPassword();
        }

        public bool MultiTenant { get; set; }
        public bool PlatformSwitching { get; set; }

        public string LoginText
        {
            get
            {
                if (MultiTenant) { return "Next"; }
                return "Login";
            }
        }

        public Color BackgroundColor { get; set; }

        public bool ShowPassword
        {
            get { if (MultiTenant) { return false; } return true; }
        }

        public bool HasStarted = false;
        public override async Task OnAppearing()
        {
            if(!HasStarted)
            {
                HasStarted = true;
                IsBusy = true;
                if(MobileSession.Current.IsLoggedIn)
                {
                    ShowMainScreen();
                    return;
                }
                if(MobileSession.Current.LastUser != null && MobileSession.Current.LastPassword != null)
                {
                    var autologged = await DoLogin(MobileSession.Current.LastUser, MobileSession.Current.LastPassword, MobileSession.Current.LastTennant, true);
                    if(!autologged)
                    {
                        MobileSession.Current.LastPassword = null;
                        MobileSession.Current.Save();
                    }
                }
                if (Storage.Current.CurrentPlatform != null && String.IsNullOrEmpty(Email))
                {
                    Email = Storage.Current.CurrentPlatform.Email;
                    OnPropertyChanged(nameof(Email));
                }
                if(Email == null && MobileSession.Current.LastUser != null)
                {
                    Email = MobileSession.Current.LastUser;
                    OnPropertyChanged(nameof(Email));
                }
                OnPropertyChanged(nameof(CurrentPlatform));
                IsBusy = false;
            }
        }

        public string CurrentPlatform
        {
            get
            {
                return Storage.Current.CurrentPlatform?.Name ?? "No Platform..";
            }
        }

        public ICommand LoginClicked { get; }
        public ICommand PlatformsClicked { get; }
        public string Email { get; set; }
        public string Password { get; set; }

        public string Platform { get; set; } = "ClickRide";
        public List<string> Platforms { get; set; } = new List<string>() { "CoreDev", "ClickRide" };
    }
}
