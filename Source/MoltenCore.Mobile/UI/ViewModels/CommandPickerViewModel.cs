using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Mobile.UI;
using MoltenCore.Mobile.Network.Hubs;
using MoltenCore.Mobile.Network.Services;
using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class CommandPickerViewModel : BasePageViewModel
    {
        public List<EntityAction> Commands;
        public List<PickerItem> Options
        {
            get
            {
                if (Commands == null) { return new List<PickerItem>(); }
                var ret = Commands.Select(s => new PickerItem { 
                    Name = s.Name,
                    Icon = (s.Icon != null) ? FontAwesomeIcons.UnicodeForCssClass(s.Icon) : null,
                    Item = s
                }).ToList();
                return ret;
            }
        }
        Action Finish;
        public Command CancelCommand { get; set; }
        public DetailsContext DetailsContext { get; set; }
        public ListingViewModelContext ListingContext { get; set; }
        public CoreClient Client = new CoreClient();
        public CommandPickerViewModel(BasePage page, DetailsContext context) : base(page)
        {
            DetailsContext = context;
            page.Title = "Actions";
            CancelCommand = new Command(async () => {
                await Page.Navigation.PopModalAsync();
                Finish = null;
            });
            Load();
        }

        public CommandPickerViewModel(BasePage page, ListingViewModelContext context) : base(page)
        {
            ListingContext = context;
            page.Title = "Actions";
            CancelCommand = new Command(async () => {
                await Page.Navigation.PopModalAsync();
                Finish = null;
            });
            Load();
        }

        public async Task Load()
        {
            IsBusy = true;
            string id = null;
            string type = null;
            if (DetailsContext != null)
            {
                id = DetailsContext.Actions.FirstOrDefault().Id;
                type = DetailsContext.Actions.FirstOrDefault().Type;
            }
            if (ListingContext != null)
            {
                type = ListingContext.Actions.FirstOrDefault().Type;
            }

            var items = await Client.GetActions(id, type);
            Commands = items;
            OnPropertyChanged(nameof(Options));
            IsBusy = false;
        }


        internal async Task Selected(PickerItem formFieledAnswerOption)
        {
            
            IsBusy = true;
            if(formFieledAnswerOption != null)
            {
                if(SessionHub.Current.IsConnected)
                {
                    try
                    {
                        var ret = await SessionHub.Current.Invoke<bool>("PerformEntityAction", 10, formFieledAnswerOption.Item);
                        if (ret)
                        {
                            //IsBusy = false;
                            //await Page.Navigation.PopModalAsync();
                        }
                        else
                        {
                            throw new Exception("Error");
                        }
                    }
                    catch(Exception e)
                    {
                        IsBusy = false;
                        await Alert("Error", "Something has gone wrong, the action may have failed.");
                        await Load();
                    }
                }
                else
                {
                    SessionHub.Current.ConnectIfNotAlready();
                    IsBusy = false;
                    await Alert("Not Connected", "The session hub is not currently connected.");
                }
            }
        }
        public class PickerItem
        {
            public string Name { get;  set; }
            public string Icon { get;  set; }
            public EntityAction Item { get;  set; }
        }

        internal async Task ActionStarted(Guid model)
        {
            
        }

        internal async Task ActionEnded(Guid model)
        {
            Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(async () => {
                await Page.Navigation.PopModalAsync();
            });
        }
    }
}
