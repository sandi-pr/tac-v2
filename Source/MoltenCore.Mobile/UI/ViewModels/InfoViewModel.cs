using MoltenCore.Mobile.UI;
using System;
using MoltenCore.Mobile.UI.Views;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Mobile.Network;
using System.Threading.Tasks;
using MoltenCore.Data.DTO.Mobile.UI;
using Xamarin.Forms;
using MoltenCore.Mobile.Network.Services;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class InfoViewModel : BasePageViewModel
    {
        public CoreClient Client = new CoreClient();

        public InfoPanelContext Model { get; set; }
        public string Type { get; set; }
        public string Id { get; set; }

        public InfoViewModel(BasePage page, string id, string type) : base(page)
        {
            Type = type;
            Id = id;
            LoadData();
        }

        public override async Task OnAppearing()
        {
            StartTimer(3);
            await LoadData();
        }

        public override async Task OnDisappearing()
        {
            StopTimer();
        }

        public override async Task TimerTicked()
        {
            await LoadDataWithLoading(false);
        }
        public async Task LoadData()
        {
            await LoadDataWithLoading(true);
        }
        public async Task LoadDataWithLoading(bool showLoading)
        {
            if (showLoading) { 
                IsBusy = true; 
                Model = null;
                OnPropertyChanged(nameof(Model));
            }
            var info = await Client.InfoContext(Type, Id);
            if(info != null)
            {
                Model = info;
                OnPropertyChanged(nameof(Model));
            }
            IsBusy = false;
        }
    }
}
