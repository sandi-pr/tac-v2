using MoltenCore.Mobile.Network.Services;
using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI.Views
{
    public class DetailsTabbedPage : ScrollableTabbedPage
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public CoreClient Client = new CoreClient();
        public DetailsTabbedPage(string id, string type)
        {
            Title = type + " Details";
            Id = id;
            Type = type;
            this.BarBackgroundColor = ShellTheme.Dark;
        }

        public async Task<bool> Populate()
        {
            try
            {
                var data = await Client.DetailsContext(Type, Id);
                if (data != null)
                {
                    if(data.Actions.Any())
                    {
                        var actions = new ToolbarItem();
                        actions.Command = new Command(()=> { 
                            
                            
                        });
                        actions.IconImageSource = new FontImageSource() { Glyph = FontAwesomeIcons.Wrench, FontFamily = (OnPlatform<string>)Application.Current.Resources["FontAwesome"], Size = 15 };
                        ToolbarItems.Add(actions);
                    }
                    foreach(var tab in data.Tabs)
                    {
                        switch (tab.TabType)
                        {
                            case MoltenCore.Data.DTO.Mobile.UI.DetailsContextTab.TabTypes.Info:
                               // var info = new InfoPage();
                               // info.Title = tab.Name;
                              //  info.RecieveId(Id, Type);
                              //  Children.Add(info);
                                break;
                            case MoltenCore.Data.DTO.Mobile.UI.DetailsContextTab.TabTypes.Map:

                                break;
                            case MoltenCore.Data.DTO.Mobile.UI.DetailsContextTab.TabTypes.Form:
                                var form = new FormPage(tab.Id, tab.Type);
                                form.Title = tab.Name;
                                Children.Add(form);
                                break;
                            case MoltenCore.Data.DTO.Mobile.UI.DetailsContextTab.TabTypes.Edit:
                                var edit = new FormPage(Id, Type);
                                edit.Title = tab.Name;
                                Children.Add(edit);
                                break;
                            case MoltenCore.Data.DTO.Mobile.UI.DetailsContextTab.TabTypes.Audit:
                                break;
                            case MoltenCore.Data.DTO.Mobile.UI.DetailsContextTab.TabTypes.Photos:
                                var photos = new PhotosPage(Id, Type);
                                photos.Title = tab.Name;
                                Children.Add(photos);
                                break;
                            case MoltenCore.Data.DTO.Mobile.UI.DetailsContextTab.TabTypes.Listing:
                                var list = new ListingPage(tab.Type, Id, Type);
                                list.Title = tab.Name;
                                Children.Add(list);
                                break;
                            case MoltenCore.Data.DTO.Mobile.UI.DetailsContextTab.TabTypes.Files:
                                var files = new FilesPage(Id, Type);
                                files.Title = tab.Name;
                                Children.Add(files);
                                break;
                            case MoltenCore.Data.DTO.Mobile.UI.DetailsContextTab.TabTypes.Comments:
                                var comments = new CommentsPage(Id, Type);
                                comments.Title = tab.Name;
                                Children.Add(comments);
                                break;
                        }
                    }
                    return true;
                }
            }
            catch
            {
            }
            return false;

        }
    }
}
