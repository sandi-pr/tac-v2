using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Mobile.UI.Views;
using MoltenCore.Mobile.Network;
using System.Threading.Tasks;
using MoltenCore.Data.DTO.Users;
using MoltenCore.Mobile.Network.Services;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class NotificationsViewModel : BasePageViewModel
    {
        UserClient Client = new UserClient();
        public NotificationsViewModel(NotificationsPage page) : base(page)
        {
            
        }
        public override async Task OnAppearing()
        {
            LoadData();
        }
        public List<Notification> Data { get; private set; }

        public async Task LoadData()
        {
            IsBusy = true;

            try
            {
                var nots = await Client.Notifications();
                if(nots != null)
                {
                    Data = nots;
                    OnPropertyChanged(nameof(Data));
                }
            }
            catch
            {

            }

            IsBusy = false;
        }
    }
}
