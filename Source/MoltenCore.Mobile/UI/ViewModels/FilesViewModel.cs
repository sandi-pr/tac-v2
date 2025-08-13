using MoltenCore.Data.DTO;
using MoltenCore.Mobile.Network.Services;
using MoltenCore.Mobile.UI;
using MoltenCore.Mobile.UI.Views;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class FilesViewModel : BasePageViewModel
    {
        public CoreClient Client = new CoreClient();
       // public List<EntityFile> Data { get; set; } = new List<EntityFile>();
        public string Type { get; set; }
        public string Id { get; set; }

        public FilesViewModel(BasePage page, string id, string type) : base(page)
        {
            Type = type;
            Id = id;
        }

        public async Task LoadData(bool showLoading = true)
        {
            if (showLoading)
            {
                IsBusy = true;
              //  Data = new List<EntityFile>();
                OnPropertyChanged(nameof(Data));
            }
            /*
            var files = await Client.Files(Type, Id);
            if (files != null)
            {
             //   Data = files;
                OnPropertyChanged(nameof(Data));
            }*/
            IsBusy = false;
        }
        /*
        internal void Selected(EntityFile file)
        {

        }*/
    }
}
