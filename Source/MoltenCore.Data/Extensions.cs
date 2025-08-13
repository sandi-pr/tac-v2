using MoltenCore.Constants.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data
{
    public static class Extensions
    {
        public static string ToHexColor(this ColorType color)
        {
            var theme = CoreData.Themes.CurrentTheme(); 
            switch (color)
            {
                case ColorType.Danger:
                    return theme.PrimaryColor;
                case ColorType.Info:
                    return theme.InfoColor;
                case ColorType.Warning:
                    return theme.WarningColor;
                case ColorType.Dark:
                    return theme.DarkColor;
                case ColorType.Success:
                    return theme.SuccessColor;
                case ColorType.Purple:
                    return theme.PurpleColor;
                case ColorType.Pink:
                    return theme.PinkColor;
                case ColorType.Cyan:
                    return theme.CyanColor;
                case ColorType.Yellow:
                    return theme.YellowColor;
                case ColorType.Brown:
                    return theme.BrownColor;
                case ColorType.Primary:
                    return theme.PrimaryColor;
                case ColorType.Secondary:
                    return theme.SecondaryColor;
            }
            return theme.PrimaryColor;
        }
    }
}
