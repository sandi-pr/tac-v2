using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI
{
    public class CssFontClassLabel : Label
    {
        public static readonly BindableProperty CssFontProperty = BindableProperty.Create(nameof(CssFont), typeof(string), typeof(CssFontClassLabel), default(string));
        public string CssFont 
        { 
            get => (string)GetValue(CssFontProperty); 
            set 
            { 
                SetValue(CssFontProperty, value); 
                SetValue(TextProperty, FontAwesomeIcons.UnicodeForCssClass(value)); 
            } 
        }

        public CssFontClassLabel() :base()
        {

        }
    }
}
