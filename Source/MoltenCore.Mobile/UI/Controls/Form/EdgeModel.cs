using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI.Controls.Form
{
    public class EdgeModel
    {
        public string Glyph { get; set; }
        public string Font { get; set; }
        public Color Color { get; set; } = ShellTheme.Dark;
        public Action Click { get; set; }
        public double WidthRequest { get; set; } = 35;
    }
}
