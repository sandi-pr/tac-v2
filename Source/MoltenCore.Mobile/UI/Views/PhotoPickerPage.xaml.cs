using MoltenCore.Data.DTO.Mobile.UI;
using MoltenCore.Mobile.UI.ViewModels;
using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using MoltenCore.Data.DTO.Interactions;
using CollectionView = Xamarin.Forms.CollectionView;

namespace MoltenCore.Mobile.UI.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PhotoPickerPage : BasePage
    {
        public PhotoPickerPage(ImagePickerModel model, Action<ImagePickerResponse> finish)
        {
            InitializeComponent();
            BindingContext = new PhotoPickerViewModel(this, model, finish);
        }

        private void CollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var col = (CollectionView)sender;
            if(e.CurrentSelection.Any())
            {
                (BindingContext as PhotoPickerViewModel).Selected(e.CurrentSelection?.FirstOrDefault() as PhotoPickerViewModel.PickerItem);
                col.SelectedItems.Clear();
                col.SelectedItem = null; 
            }
        }
    }
}