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
    public partial class CommentsControl : DetailsViewControl
    {
        public CommentsControl(BasePage page, string id, string type)
        {
            InitializeComponent();
            BindingContext = new CommentsViewModel(page, id, type);
        }

        public override async Task Update()
        {
            (BindingContext as CommentsViewModel).LoadData();
        }

        public CommentsControl()
        {
            InitializeComponent();
        }

        private void CollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
           // (BindingContext as CommentsViewModel).Selected(e.CurrentSelection?.FirstOrDefault() as EntityComment);
        }
    }
}