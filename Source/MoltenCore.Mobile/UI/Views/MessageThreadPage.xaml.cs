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
    public partial class MessageThreadPage : BasePage
    {
        public MessageThreadPage(Guid id)
        {
            InitializeComponent();
            BindingContext = new MessageThreadViewModel(this, id);
            Listing.Scrolled += (s, x) => { ScrollY = x.ScrollY; if (ScrollY > ScrollYMax) { ScrollYMax = ScrollY; } };
        }
        public double ScrollY { get; set; }
        public double ScrollYMax { get; set; }

        private void Entry_TextChanged(object sender, TextChangedEventArgs e)
        {
            (BindingContext as MessageThreadViewModel).Typing();
            if(e.NewTextValue != null && e.NewTextValue.EndsWith(Environment.NewLine))
            {
                (BindingContext as MessageThreadViewModel).SendMessage(null);
            }
        }

        private void Entry_Completed(object sender, EventArgs e)
        {

        }

        public bool AtBottom()
        {
            return ScrollY >= ScrollYMax;
        }

        public void ScrollTo(object item, bool animated = true)
        {
            Listing.ScrollTo(item, ScrollToPosition.End, animated);
        }

        internal void FocusEntry()
        {
            if(MessageBox != null)
            {
                var bottom = AtBottom();
                MessageBox.Focus();
                if(bottom)
                {
                    (BindingContext as MessageThreadViewModel).ScrollToBottom(false);
                }
            }
        }
    }
}