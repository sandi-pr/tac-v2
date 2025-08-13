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
    public partial class FormControl : DetailsViewControl
    {
        public FormControl(BasePage page, string id, string type)
        {
            InitializeComponent();
            BindingContext = new FormViewModel(page, id, type);
        }

        public override async Task Update()
        {
            (BindingContext as FormViewModel).LoadData();
        }

        public FormControl()
        {
            InitializeComponent();
        }
    }
}