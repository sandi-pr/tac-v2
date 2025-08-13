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
    public partial class ListingControl : DetailsViewControl
    {
        public ListingControl(Mobile.UI.BasePage page, string type, string parentId, string parentType)
        {
            InitializeComponent();
            BindingContext = new ListingViewModel(page, type, parentId, parentType);
        }

        public ListingControl(Mobile.UI.BasePage page, string type)
        {
            InitializeComponent();
            BindingContext = new ListingViewModel(page, type);
        }

        public override async Task Update()
        {
            (BindingContext as ListingViewModel).LoadData();
        }
        public ListingControl()
        {
            InitializeComponent();
        }

        private void ListView_Scrolled(object sender, ScrolledEventArgs e)
        {
            if(BindingContext != null)
            {
                if(BindingContext is ListingViewModel)
                {
                    (BindingContext as ListingViewModel).Scrolled();
                }
            }
        }

        private void ListView_ItemAppearing(object sender, ItemVisibilityEventArgs e)
        {
            if (BindingContext != null)
            {
                if (BindingContext is ListingViewModel)
                {
                    (BindingContext as ListingViewModel).ItemAppearing(e.ItemIndex);
                }
            }
        }

        private void ListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if(e.SelectedItem != null)
            {
                if (BindingContext != null)
                {
                    if (BindingContext is ListingViewModel)
                    {
                        (BindingContext as ListingViewModel).ItemSelected(e.SelectedItem as MoltenCore.Data.DTO.Mobile.UI.ListingItem);
                    }
                }
            }
            if((sender as ListView) != null)
            {
                (sender as ListView).SelectedItem = null;
            }
        }

        private void CollectionGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (BindingContext != null)
            {
                if (e.CurrentSelection.FirstOrDefault() != null)
                {
                    if (BindingContext != null)
                    {
                        if (BindingContext is ListingViewModel)
                        {
                            (BindingContext as ListingViewModel).ItemSelected(e.CurrentSelection.FirstOrDefault() as MoltenCore.Data.DTO.Mobile.UI.ListingItem);
                        }
                    }
                }
                if ((sender as CollectionView) != null)
                {
                    (sender as CollectionView).SelectedItem = null;
                }
            }
        }

        private void CollectionGrid_Scrolled(object sender, ItemsViewScrolledEventArgs e)
        {
            if (BindingContext != null)
            {
                if (BindingContext is ListingViewModel)
                {
                    (BindingContext as ListingViewModel).ItemAppearing(e.CenterItemIndex);
                }
            }
        }
    }
}