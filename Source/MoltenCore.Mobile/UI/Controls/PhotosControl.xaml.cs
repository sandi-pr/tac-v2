using MoltenCore.Data.DTO;
using MoltenCore.Mobile.UI.ViewModels;
using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MoltenCore.Mobile.UI.Controls
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PhotosControl : DetailsViewControl
    {
        public PhotosControl(BasePage page, string id, string type)
        {
            InitializeComponent();
            BindingContext = new PhotosViewModel(page, id, type);
        }

        public override async Task Update()
        {
            (BindingContext as PhotosViewModel).LoadData();
        }

        public PhotosControl()
        {
            InitializeComponent();
        }

        private void CollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            (BindingContext as PhotosViewModel).Selected(e.CurrentSelection?.FirstOrDefault() as EntityImage,Swiper);
        }
    }
}