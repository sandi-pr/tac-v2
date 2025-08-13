using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Mobile.UI.Views;
using MoltenCore.Data.DTO.Users;
using MoltenCore.Mobile.Network;
using MoltenCore.Mobile.Network.Hubs;
using MoltenCore.Mobile.Network.Services;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class MessagingViewModel : BasePageViewModel
    {
        public static MessagingViewModel Current { get; set; }
        public List<ChatRoom> Data { get; private set; }
        public Command ReloadCommand { get; set; }
        public Command Newchat { get; set; }
        public MessagingViewModel(MessagingPage page) : base(page)
        {
            ReloadCommand = new Command(async () => { await LoadData(); });
            Current = this;
            Newchat = new Command(async ()=> {
                var me = await ChatHub.Current.Who();
                var x = "";
            });
            LoadData();
        }  

        internal async Task ShowRoom(ChatRoom room)
        {
            var page = new MessageThreadPage(room.Id);
            await Page.Navigation.PushAsync(page);
        }

        public override async Task OnAppearing()
        {
            await ChatHub.Current.ConnectIfNotAlready();
            LoadData();
        }

        public override async Task OnDisappearing()
        {
            //Hub.Destroy();
        }

        bool InitalLoad = true;
        public async Task LoadData()
        {
            if (InitalLoad) { IsBusy = true; }

            try
            {
                var nots = await ChatHub.Current.Rooms();
                if (nots != null)
                {
                    Data = nots;
                    OnPropertyChanged(nameof(Data));
                    InitalLoad = false;
                }
            }
            catch
            {

            }

            IsBusy = false;
        }
    }
}
