using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Mobile.UI.Views;
using MoltenCore.Data.DTO.Users;
using MoltenCore.Mobile.Network;
using System.Threading.Tasks;
using MoltenCore.Mobile.Network.Services;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class UserDirectoryViewModel : BasePageViewModel
    {
        UserClient Client = new UserClient();
        public UserDirectoryViewModel(UserDirectoryPage page) : base(page)
        {
            
        }

        public override async Task OnAppearing()
        {
            LoadData();
        }
        public List<User> Data { get; private set; }

        public async Task LoadData()
        {
            IsBusy = true;

            try
            {
                var nots = await Client.Directory();
                if (nots != null)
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
