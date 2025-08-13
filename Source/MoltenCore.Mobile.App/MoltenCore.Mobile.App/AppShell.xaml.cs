using MoltenCore.Data.DTO.Mobile.UI.Shell;
using MoltenCore.Data.DTO.Users;
using MoltenCore.Mobile.UI;
using MoltenCore.Mobile.UI.ViewModels;
using MoltenCore.Mobile.UI.Views;
using MoltenCore.Mobile.Network;
using MoltenCore.Mobile.Session;
using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using MoltenCore.Mobile.Core.UI;

namespace MoltenCore.Mobile.App
{
    public partial class AppShell : CoreUIAppShell
    {

        public AppShell()
        {
            InitializeComponent();
            BindingContext = new AppShellViewModel(this);

        }
    }
}
