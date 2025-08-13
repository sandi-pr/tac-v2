using MoltenCore.Data.DTO.Mobile.UI;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI
{
    public class CssBackgroundView : Xamarin.Forms.WebView
    {
        public static readonly BindableProperty BgProperty = BindableProperty.Create(nameof(Bg), typeof(string), typeof(CssBackgroundView), default(string));
        public string Bg { get => (string)GetValue(BgProperty); set { SetValue(BgProperty, value); ReDraw(); } }


        protected override void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            base.OnPropertyChanged(propertyName);
            if (propertyName == "Bg")
            {
                BackgroundColor = Color.FromHex(Bg);
                ReDraw();
            }
        }
        public void ReDraw()
        {
            var htmlSource = new HtmlWebViewSource();
            htmlSource.Html = "<html style=\"height:100%;padding:0px;margin:0px;\"><body style=\"height:100%;padding:0px;margin:0px;\"><div style=\"width:100%;height:100%;" + Bg + "\"></div></body></html>";
            Source = htmlSource;
            Reload();
        }
        public CssBackgroundView() { BackgroundColor = ShellTheme.Primary; ReDraw(); }

    }
}
