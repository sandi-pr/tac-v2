using Microsoft.Extensions.FileProviders;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Text;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI
{
    public class ParticlesView : WebView
    {
        public static readonly BindableProperty BGColorProperty = BindableProperty.Create(nameof(Xamarin.Forms.Color), typeof(Xamarin.Forms.Color), typeof(ParticlesView), default(Xamarin.Forms.Color));
        public Xamarin.Forms.Color BGColor { get => (Xamarin.Forms.Color)GetValue(BGColorProperty); set { SetValue(BGColorProperty, value); Draw(); } }

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();
            Draw();
        }
        public void Draw()
        {
            var htmlSource = new HtmlWebViewSource();
            var hex = BGColor.ToHex();
            htmlSource.Html = ExtensionMethods.GetResource("Embedded.particles.html").Replace("[color]", hex.Substring(3, 6));
            Source = htmlSource;
            Reload();
            
        }
        public ParticlesView() { 
            var htmlSource = new HtmlWebViewSource();
            htmlSource.Html = ExtensionMethods.GetResource("Embedded.particles.html").Replace("[color]", "#" + BGColor.ToHex().Substring(3,6));
            Source = htmlSource;
            
        }
        public ParticlesView(string backgroundColor)
        {
            BGColor = Xamarin.Forms.Color.FromHex(backgroundColor);
            var htmlSource = new HtmlWebViewSource();
            htmlSource.Html = ExtensionMethods.GetResource("Embedded.particles.html").Replace("[color]", BGColor.ToHex().Substring(0, 7));
            Source = htmlSource;
        }

    }
}
