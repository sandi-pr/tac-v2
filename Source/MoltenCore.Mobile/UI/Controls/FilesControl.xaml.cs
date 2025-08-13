using MoltenCore.Data.DTO;
using MoltenCore.Mobile.UI;
using MoltenCore.Mobile.UI.ViewModels;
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
    public partial class FilesControl : DetailsViewControl
    {
        public FilesControl(BasePage page, string id, string type)
        {
            InitializeComponent();
            BindingContext = new FilesViewModel(page, id, type);
        }

        public override async Task Update()
        {
            (BindingContext as FilesViewModel).LoadData();
        }

        public FilesControl()
        {
            InitializeComponent();
        }

        private void CollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
           // (BindingContext as FilesViewModel).Selected(e.CurrentSelection?.FirstOrDefault() as EntityFile);
        }
    }
}