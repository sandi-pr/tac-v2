using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Mobile.UI.Views;
using MoltenCore.Mobile.Network.Services;
using MoltenCore.Mobile.UI.Controls;
using System.Threading.Tasks;
using Xamarin.Forms;
using MoltenCore.Mobile.Session;
using System.Linq;
using Sharpnado.Tabs;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class DetailsViewModel : BasePageViewModel
    {
        public DetailsViewModel(DetailsPage page, string id, string type) : base(page)
        {
            DataId = id;
            Type = type;
        }

        public string DataId { get; set; }
        public string Type { get; set; }
        public CoreClient Client = new CoreClient();
        public int SelectedTabIndex { get; set; }
        public List<DetailsViewControl> Pages { get; set; } = new List<DetailsViewControl>();
        public string ModelHeading { get; set; }
        public DetailsViewControl LastPage { get; set; }
        public object Data { get; set; }

        public override async Task OnAppearing()
        {
            try
            {
                LastPage?.Update();
            }
            catch { }            
        }

        public async Task<bool> Populate(Sharpnado.Tabs.ViewSwitcher switcher, Sharpnado.Tabs.TabHostView tabhost, DetailsPage detailsPage = null)
        {
            try
            {
                var data = await Client.DetailsContext(Type, DataId);
                Title = data.PageTitle;
                ModelHeading = data.ModelTitle;
                OnPropertyChanged(nameof(ModelHeading));
                if (data != null)
                {
                    Data = data;
                    if (data.Actions.Any() && !Page.ToolbarItems.Any())
                    {
                        var actions = new ToolbarItem();
                        actions.Command = new Command(async () => {
                            // var clicked = await SelectionSheet("Actions", data.Actions.Select(s => s.Name).ToArray());
                            await MobileSession.Current.CurrentPage.Navigation.PushModalAsync(new NavigationPage(new CommandPickerPage(data)) { BarBackgroundColor = ShellTheme.Primary });
                        });
                        actions.IconImageSource = new FontImageSource() { Glyph = FontAwesomeIcons.EllipsisV, FontFamily = (OnPlatform<string>)Application.Current.Resources["FontAwesome"], Size = 22 };
                        Page.ToolbarItems.Add(actions);
                    }
                    Page.Title = Title;
                    foreach (var tab in data.Tabs)
                    {
                        switch (tab.TabType)
                        {
                            case MoltenCore.Data.DTO.Mobile.UI.DetailsContextTab.TabTypes.Info:
                                AddTab(tab, tabhost);
                                var info = new InfoControl(Page, DataId, Type);
                                switcher.Children.Add(info);
                                Pages.Add(info);
                                break;

                            case MoltenCore.Data.DTO.Mobile.UI.DetailsContextTab.TabTypes.Map:
                                break;

                            case MoltenCore.Data.DTO.Mobile.UI.DetailsContextTab.TabTypes.Form:
                                AddTab(tab, tabhost);
                                var form = new FormControl(Page, tab.Id, tab.Type);
                                switcher.Children.Add(form);
                                Pages.Add(form);
                                break;

                            case MoltenCore.Data.DTO.Mobile.UI.DetailsContextTab.TabTypes.Edit:
                                AddTab(tab, tabhost);
                                var edit = new FormControl(Page, DataId, Type);
                                switcher.Children.Add(edit);
                                Pages.Add(edit);
                                break;

                            case MoltenCore.Data.DTO.Mobile.UI.DetailsContextTab.TabTypes.Audit:
                                break;

                            case MoltenCore.Data.DTO.Mobile.UI.DetailsContextTab.TabTypes.Photos:
                                AddTab(tab, tabhost);
                                var photos = new PhotosControl(Page, DataId, Type);
                                switcher.Children.Add(photos);
                                Pages.Add(photos);
                                break;

                            case MoltenCore.Data.DTO.Mobile.UI.DetailsContextTab.TabTypes.Listing:
                                AddTab(tab, tabhost);
                                var list = new ListingControl(Page, tab.Type, DataId, Type);
                                switcher.Children.Add(list);
                                Pages.Add(list);
                                break;

                            case MoltenCore.Data.DTO.Mobile.UI.DetailsContextTab.TabTypes.Files:
                                AddTab(tab, tabhost);
                                var files = new FilesControl(Page, DataId, Type);
                                switcher.Children.Add(files);
                                Pages.Add(files);
                                break;

                            case MoltenCore.Data.DTO.Mobile.UI.DetailsContextTab.TabTypes.Comments:
                                AddTab(tab, tabhost);
                                var comments = new CommentsControl(Page, DataId, Type);
                                switcher.Children.Add(comments);
                                Pages.Add(comments);
                                break;
                        }
                    }
                    tabhost.SelectedIndex = 0;
                    Task.Run(async delegate
                    {
                        Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(delegate {
                            tabhost.SelectedIndex = 1;
                            detailsPage.OnTabChange(true);
                            tabhost.SelectedIndex = 0;
                            detailsPage.OnTabChange(true);
                        });
                    });
                    return true;
                }
            }
            catch(Exception e)
            {
            }
            return false;

        }

        public void AddTab(MoltenCore.Data.DTO.Mobile.UI.DetailsContextTab tab, TabHostView tabhost)
        {
            var badge = new BadgeView() { Text = tab.Badge, BackgroundColor = ShellTheme.Danger, TextColor = Color.White };
            if (tab.Badge == null || tab.Badge == "")
            {
                badge = null;
            }
            tabhost.Tabs.Add(new CustomTab()
            {
                Padding = new Thickness(10, 0, 10, 0),
                Label = tab.Name,
                Icon = FontAwesomeIcons.UnicodeForCssClass(tab.Icon),
                Margin = new Thickness(0, 0, 0, 0),
                UnselectedLabelColor = ShellTheme.Dark,
                SelectedTabColor = ShellTheme.Primary,
                UnderlineAllTab = true,
                Badge = badge,

            });
        }
    }
}
