using MoltenCore.Data.DTO.Users;
using MoltenCore.Mobile.UI.ViewModels;
using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MoltenCore.Mobile.UI.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MessagingPage : BasePage
    {
        public MessagingPage()
        {
            InitializeComponent();
            BindingContext = new MessagingViewModel(this);
        }

        private void ListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem != null)
            {
                var room = e.SelectedItem as ChatRoom;
                (BindingContext as MessagingViewModel).ShowRoom(room);
                (sender as ListView).SelectedItem = null;
            }
        }
    }
}