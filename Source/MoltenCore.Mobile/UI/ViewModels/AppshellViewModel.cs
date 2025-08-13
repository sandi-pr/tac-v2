using MoltenCore.Data.DTO.Mobile.UI.Shell;
using MoltenCore.Data.DTO.Users;
using MoltenCore.Mobile.UI.Views;
using MoltenCore.Mobile.Network;
using MoltenCore.Mobile.Network.Services;
using MoltenCore.Mobile.Session;
using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using MoltenCore.Mobile.Core.UI;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class AppShellViewModel : BasePageViewModel
    {
        public CurrentUser CurrentUser => MobileSession.Current.Me;
        public Command Logout { get; set; }
        public Command Settings { get; set; }
        public Command Profile { get; set; }
        CoreUIAppShell AppShell { get; set; }
        CoreClient CoreClient = new CoreClient();
        UserClient UserClient = new UserClient();
        public AppShellViewModel(CoreUIAppShell shell) : base(null)
        {
            AppShell = shell;
            OnPropertyChanged(nameof(CurrentUser));
    

            Logout = new Command(async () => { MobileSession.Current.Logout(); CoreUIApp.Current.MainPage = new NavigationPage( new LoginPage()); });
            Settings = new Command(async () => { AppShell.Navigation.PushModalAsync(new NavigationPage(new AccountSettingsPage())); });
            Profile = new Command(async () => { AppShell.Navigation.PushModalAsync(new NavigationPage(new ProfilePage(CurrentUser))); });

            UpdateShell();
            UpdateCurrentUser();
        }

        bool Reloading = false;
        internal async Task HotReloaded()
        {
            if(!Reloading)
            {
                Reloading = true;
                await Task.Delay(2500);
                Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(delegate {
                    UpdateShell();
                });
                Reloading = false;
            }
        }

        public async Task UpdateCurrentUser()
        {        
            await UserClient.Me();
            OnPropertyChanged(nameof(CurrentUser));
        }

        public async Task UpdateShell()
        {
            var shellContext = await CoreClient.ShellContext();
            Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(delegate {
                LoadShellContext(shellContext);
            });
        }

        public void LoadShellContext(ShellNavigationContext context)
        {
            var icon = "falight.ttf#Regular";
            if (Xamarin.Essentials.DeviceInfo.Platform == DevicePlatform.iOS) { icon = "Font Awesome 5 Pro"; }
            try
            {
                if (context == null) { return; }
                foreach (var flyoutDefinition in context.FlyoutItems)
                {
                    if (flyoutDefinition.IsMenuItem)
                    {
                        var flyoutItem = new MenuItem()
                        {
                            Text = flyoutDefinition.Title,
                            IconImageSource = new FontImageSource() { FontFamily = "", Glyph = "" }
                        };
                        AppShell.Items.Add(flyoutItem);
                    }
                    else
                    {
                        var flyoutItem = new FlyoutItem()
                        {
                            Title = flyoutDefinition.Title,
                            Route = flyoutDefinition.Route,
                            Icon = new FontImageSource() { FontFamily = icon, Glyph = FontAwesomeIcons.UnicodeForCssClass(flyoutDefinition.Icon) },
                            IsVisible = flyoutDefinition.IsVisible,
                            FlyoutDisplayOptions = (FlyoutDisplayOptions)((int)flyoutDefinition.DisplayOptions),

                        };
                        Shell.SetTabBarIsVisible(flyoutItem, flyoutDefinition.TabBarVisible);
                        AppShell.Items.Add(flyoutItem);

                        foreach (var tabDefinition in flyoutDefinition.Tabs)
                        {
                            var flyoutTab = new Tab()
                            {
                                Title = tabDefinition.Title,
                                Route = tabDefinition.Route,
                                Icon = new FontImageSource() { FontFamily = icon, Glyph = FontAwesomeIcons.UnicodeForCssClass(tabDefinition.Icon) },
                                IsVisible = tabDefinition.IsVisible,
                                FlyoutDisplayOptions = (FlyoutDisplayOptions)((int)tabDefinition.DisplayOptions)
                            };
                            Shell.SetTabBarIsVisible(flyoutTab, tabDefinition.TabBarVisible);
                            flyoutItem.Items.Add(flyoutTab);

                            foreach (var contentDefinition in tabDefinition.Content)
                            {
                                var flyoutContent = new ShellContent()
                                {
                                    Title = contentDefinition.Title,
                                    Route = contentDefinition.Route,
                                    Icon = new FontImageSource() { FontFamily = icon, Glyph = FontAwesomeIcons.UnicodeForCssClass(contentDefinition.Icon) },
                                    IsVisible = contentDefinition.IsVisible,
                                    ContentTemplate = new DataTemplate(() =>
                                    {
                                        return LoadPage(contentDefinition);
                                    }),

                                };
                                Shell.SetTabBarIsVisible(flyoutContent, contentDefinition.TabBarVisible);
                                flyoutTab.Items.Add(flyoutContent);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {

            }
        }



        public object LoadPage(ShellContentContext contentDefinition)
        {
            switch (contentDefinition.Type)
            {
                case ContentType.Listing:
                    return new ListingPage(contentDefinition.Parameters[0].Value);
                case ContentType.Dashboard:
                    return new DashboardPage();
                case ContentType.Create:
                   // return new FormPage();
                case ContentType.Edit:
                   // return new FormPage();
                case ContentType.Map:
                    return new MapPage();
                case ContentType.GenericPage:
                    return new ContentPage();
                case ContentType.TypeAdminSettings:
                    break;
                case ContentType.Info:
                   // return new InfoPage(Id,Type);
                case ContentType.Audit:
                    return new AuditPage();
                case ContentType.Comments:
                    break;
                case ContentType.Attachments:
                    break;
                case ContentType.Notifications:
                    return new NotificationsPage();
                case ContentType.Messaging:
                    return new MessagingPage();
                case ContentType.Tasks:
                    return new TasksPage();
                case ContentType.UserDirectory:
                    return new UserDirectoryPage();
                case ContentType.Home:
                    return new HomePage();
            }
            return new ContentPage();
        }
    }
}
