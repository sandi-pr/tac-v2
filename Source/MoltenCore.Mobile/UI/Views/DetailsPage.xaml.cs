using MoltenCore.Mobile.UI.Controls;
using MoltenCore.Mobile.UI.ViewModels;
using MoltenCore.Mobile.Network.Services;
using MoltenCore.Mobile.UI;
using Sharpnado.Tabs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using MoltenCore.Mobile.Session;

namespace MoltenCore.Mobile.UI.Views
{
    [QueryProperty("Id", "id")]
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class DetailsPage : BasePage
    {
        public DetailsPage(string id, string type)
        {
            InitializeComponent();
            BindingContext = new DetailsViewModel(this, id, type);
        }
        bool Setup = false;

        DetailsViewModel ViewModel => (BindingContext as DetailsViewModel);
        public async Task<bool> Populate()
        {
            if (!Setup)
            {
                Setup = true;
                TabHost.SelectedTabIndexChanged += (x, y) => {
                    OnTabChange();
                };
            }
            return await ViewModel.Populate(Switcher, TabHost, this);
        }

        public void OnTabChange(bool force = false)
        {
            var page = ViewModel.Pages[TabHost.SelectedIndex];
            if (page != ViewModel.LastPage || force)
            {
                ViewModel.LastPage = page;
                Task.Run(async delegate
                {
                    Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async delegate
                    {
                        await page.Update();
                    });
                });
            }
        }
    }
}