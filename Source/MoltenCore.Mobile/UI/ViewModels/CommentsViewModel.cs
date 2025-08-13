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
    public class CommentsViewModel : BasePageViewModel
    {
        public CoreClient Client = new CoreClient();
      //  public List<EntityComment> Data { get; set; } = new List<EntityComment>();
        public string Type { get; set; }
        public string Id { get; set; }

        public CommentsViewModel(BasePage page, string id, string type) : base(page)
        {
            Type = type;
            Id = id;
        }

        public async Task LoadData(bool showLoading = true)
        {
            if (showLoading)
            {
                IsBusy = true;
               // Data = new List<EntityComment>();
             //   OnPropertyChanged(nameof(Data));
            }
           // var comments = await Client.Comments(Type, Id);
          //  if (comments != null)
           // {
               // Data = comments;
            //    OnPropertyChanged(nameof(Data));
          //  }
            IsBusy = false;
        }
/*
        internal void Selected(EntityComment comment)
        {

        }*/
    }
}
