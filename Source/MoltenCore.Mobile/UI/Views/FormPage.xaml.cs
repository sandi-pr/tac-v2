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

namespace MoltenCore.Mobile.UI.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class FormPage : BasePage, IDetailsSubPage
    {
        public FormPage(string id, string type, string parentId = null, string parentType = null, bool redirectAfterCreate = true)
        {
            InitializeComponent();
            BindingContext = new FormViewModel(this, id, type, parentType, parentId, redirectAfterCreate);
        }

        public FormPage(InputDialogueModel model, Action<InputDialogueResponse> save)
        {
            InitializeComponent();
            BindingContext = new FormViewModel(this, model, save);
        }


        public DetailsPageModes Mode { get; set; }
        public void RecieveId(string id, string type)
        {
            if (Mode == DetailsPageModes.ShellControlled)
            {
                (BindingContext as FormViewModel).UpdateMetadata(id, type);
            }
        }
    }
}