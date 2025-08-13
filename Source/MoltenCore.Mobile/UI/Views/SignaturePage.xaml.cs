using MoltenCore.Data.DTO.Mobile.UI;
using MoltenCore.Mobile.UI.ViewModels;
using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using ListView = Xamarin.Forms.ListView;
using SignaturePad.Forms;
using System.IO;
using MoltenCore.Data.DTO.Interactions;

namespace MoltenCore.Mobile.UI.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SignaturePage : BasePage
    {
        public SignaturePage(RequestSignatureModel model, Action<RequestSignatureResponse> onReturn)
        {
            InitializeComponent();
            BindingContext = new SignatureViewModel(this, model, signaturePadView.GetImageStreamAsync, onReturn);

        }
    }
}