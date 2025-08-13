using MoltenCore.Constants.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Utility
{
    public static class ColorUtility
    {
        public static string ToHexColour(this ColorType color)
        {
            return ColorFromType(color);
        }

        public static string ToPaleHexColour(this ColorType color)
        {
            return PaleColorFromType(color);
        }
        public static ColorType RandomColor()
        {
            var max = Enum.GetValues(typeof(ColorType)).Length;
            var index = RandomUtility.Random.Next(0, max);
            return IndexColor(index);
        }

        public static ColorType IndexColor(int index)
        {
                var colors = Enum.GetValues(typeof(ColorType));
            try
            {
                if (index >= colors.Length)
                {
                    index = index - colors.Length;
                    if (index > colors.Length) { index = 0; }
                    if (index < 0) { index = 0; }
                }
                return (ColorType)colors.GetValue(index);
            }
            catch { return (ColorType)colors.GetValue(3); }
        }

        public static string ColorFromType(ColorType color)
        {
            switch (color)
            {
                case ColorType.Danger:
                    return "#f96868";
                case ColorType.Info:
                    return "#48b0f7";
                case ColorType.Warning:
                    return "#f2a654";
                case ColorType.Dark:
                    return "#465161";
                case ColorType.Success:
                    return "#46be8a";
                case ColorType.Purple:
                    return "#926dde";
                case ColorType.Pink:
                    return "#f96197";
                case ColorType.Cyan:
                    return "#57c7d4";
                case ColorType.Yellow:
                    return "#fdd501";
                case ColorType.Brown:
                    return "#8d6658";
            }
            return "";
        }

        public static string PaleColorFromType(ColorType color)
        {
            switch (color)
            {
                case ColorType.Danger:
                    return "#fce3e3";
                case ColorType.Info:
                    return "#e3f3fc";
                case ColorType.Warning:
                    return "#fcf0e3";
                case ColorType.Dark:
                    return "#c8c8c8";
                case ColorType.Success:
                    return "#e3fcf2";
                case ColorType.Purple:
                    return "#ece3fc";
                case ColorType.Pink:
                    return "#fce3ec";
                case ColorType.Cyan:
                    return "#e3fafc";
                case ColorType.Yellow:
                    return "#fcf8e3";
                case ColorType.Brown:
                    return "#eddcd5";
            }
            return "";
        }
    }
}
