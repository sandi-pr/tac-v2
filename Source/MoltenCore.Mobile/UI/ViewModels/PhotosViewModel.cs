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
using MoltenCore.Data.DTO;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class PhotosViewModel : BasePageViewModel
    {
        public CoreClient Client = new CoreClient();
        public List<EntityImage> Data { get; set; } = new List<EntityImage>();
        public string Type { get; set; }
        public string Id { get; set; }

        public Command AddCommand { get; set; }
        public Command CameraCommand { get; set; }

        public PhotosViewModel(BasePage page, string id, string type) : base(page)
        {
            Type = type;
            Id = id;
            AddCommand = new Command(async ()=> {
                await Page.Navigation.PushModalAsync(new NavigationPage(new FormPage(null, "ImageAttachment", Id, Type, false)));
            });
            CameraCommand = new Command(() => {

            });
        }

        public async Task LoadData(bool showLoading = true)
        {
            if (showLoading) { 
                IsBusy = true;
                Data = new List<EntityImage>();
                OnPropertyChanged(nameof(Data));
            }
            var images = await Client.Images(Type, Id);
            if(images != null)
            {
                Data = images;
                OnPropertyChanged(nameof(Data));
            }
            IsBusy = false;
        }

        public bool GalleryMode = false;

        public bool ShowSwiper
        {
            get { return GalleryMode; }
        }

        public bool ShowGrid
        {
            get { return !GalleryMode; }
        }

        public Xamarin.Forms.Thickness Padding
        {
            get { if (ShowGrid) { return new Xamarin.Forms.Thickness(10, 10, 10, 10); } else { return new Xamarin.Forms.Thickness(0,0,0,0); } }
        }

        internal void Selected(EntityImage entityImage, Xamarin.Forms.CarouselView swiper)
        {
            if (entityImage == null) { return; }
            var index = Data.IndexOf(entityImage);
            swiper.Position = index;
            GalleryMode = true;
            OnPropertyChanged(nameof(ShowSwiper));
            OnPropertyChanged(nameof(ShowGrid));
            OnPropertyChanged(nameof(Padding));
        }
    }
}
