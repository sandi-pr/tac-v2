using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Xamarin.Forms;

namespace MoltenCore.Mobile.UI
{
    public static class ShellTheme
    {
        public static Color LoadingBackground => Color.FromHex("#D9000000");

        public static Color PrimaryOverride { get; set; } = Color.Default;
        public static Color Primary
        {
            get
            {
                if (PrimaryOverride != Color.Default) { return PrimaryOverride; }
                return Color.FromHex(Colors.Primary);
            }
        }
        public static Color Secondary => Color.FromHex(Colors.Secondary);
        public static Color Dark => Color.FromHex(Colors.Dark);
        public static Color Success => Color.FromHex(Colors.Success);
        public static Color Warning => Color.FromHex(Colors.Warning);
        public static Color Danger => Color.FromHex(Colors.Danger);
        public static Color Info => Color.FromHex(Colors.Info);

        public static Color Pink => Color.FromHex(Colors.Pink);
        public static Color Purple => Color.FromHex(Colors.Purple);
        public static Color Brown => Color.FromHex(Colors.Brown);
        public static Color Cyan => Color.FromHex(Colors.Cyan);
        public static Color Yellow => Color.FromHex(Colors.Yellow);

        public static Color Background => Color.FromHex(Colors.Background);
        public static Color MenuBackground => Color.FromHex(Colors.MenuBackground);

        public static class Colors
        {
            public static string Primary { get; set; } = "#3498db";
            public static string Secondary { get; set; } = "#e4e7ea";
            public static string Dark { get; set; } = "#465161";
            public static string Success { get; set; } = "#15c377";
            public static string Warning { get; set; } = "#faa64b";
            public static string Danger { get; set; } = "#f96868";
            public static string Info { get; set; } = "#48b0f7";

            public static string Pink { get; set; } = "#fce3ec";
            public static string Purple { get; set; } = "#926dde";
            public static string Brown { get; set; } = "#8d6658";
            public static string Cyan { get; set; } = "#57c7d4";
            public static string Yellow { get; set; } = "#fcc525";

            public static string Background { get; set; } = "#f5f6fa";
            public static string MenuBackground { get; set; } = "#242a33";
        }
    }
}
