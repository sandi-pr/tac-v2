using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI.Controls
{
    public class DetailsViewControl : ContentView
    {
        public virtual async Task Update()
        {
            if(BindingContext != null)
            {
                if(BindingContext.GetType().GetMethod("LoadData") != null)
                {
                    BindingContext.GetType().GetMethod("LoadData").Invoke(BindingContext, new object[] { });
                }
            }
        }
    }
}
