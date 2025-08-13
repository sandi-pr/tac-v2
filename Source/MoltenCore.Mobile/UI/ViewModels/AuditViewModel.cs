using MoltenCore.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Mobile.UI.Views;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI.ViewModels
{
    public class AuditViewModel : BasePageViewModel
    {
        public AuditViewModel(BasePage page) : base(page)
        {
            Back = new Command(async ()=> { await Shell.Current.GoToAsync("//" + Type + "/home"); });
        }
        public string Type { get; set; }
        public string Id { get; set; }

        internal void UpdateMetadata(string id, string type)
        {
            if (id != Id && Type != type)
            {
                Type = type;
                Id = id;
            }
        }
        public Command Back { get; set; }
    }
}
