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
    public partial class InfoControl : DetailsViewControl
    {
        public InfoControl(BasePage page, string id, string type)
        {
            InitializeComponent();
            BindingContext = new InfoViewModel(page, id, type);
        }
        public InfoControl()
        {
            InitializeComponent();
        }
    }
}