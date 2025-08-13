using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Mobile.UI.Views;
using MoltenCore.Data.DTO.Users;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class ProfileViewModel : BasePageViewModel
    {
        public User Model { get; set; }
        public ProfileViewModel(ProfilePage page, User user) : base(page)
        {
            Model = user;
            Close = new Command(async ()=> { await Page.Navigation.PopModalAsync(); });
        }

        public Command Close { get; set; }
    }
}
