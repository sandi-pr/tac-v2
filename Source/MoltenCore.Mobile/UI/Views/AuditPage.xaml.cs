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
    public partial class AuditPage : BasePage, IDetailsSubPage
    {
        public AuditPage()
        {
            InitializeComponent();
            BindingContext = new AuditViewModel(this);
        }

        public DetailsPageModes Mode { get; set; }


        public void RecieveId(string id, string type)
        {
            if(Mode == DetailsPageModes.ShellControlled)
            {
                (BindingContext as AuditViewModel).UpdateMetadata(id, type);
            }
        }
    }

    public interface IDetailsSubPage 
    {
        void RecieveId(string id, string type);
        DetailsPageModes Mode { get; set; }
    }

    public enum DetailsPageModes
    {
        ShellControlled,
        Custom
    }
}