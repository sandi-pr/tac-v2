using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Mobile
{
    public class MobileTheme
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string PrimaryColor { get; set; } = "#3498db";

        public string SecondaryColor { get; set; } = "#e4e7ea";

        public string DarkColor { get; set; } = "#465161";

        public string SuccessColor { get; set; } = "#15c377";

        public string WarningColor { get; set; } = "#faa64b";

        public string DangerColor { get; set; } = "#f96868";

        public string InfoColor { get; set; } = "#48b0f7";

        public string PinkColor { get; set; } = "#fce3ec";

        public string PurpleColor { get; set; } = "#926dde";

        public string BrownColor { get; set; } = "#8d6658";

        public string CyanColor { get; set; } = "#57c7d4";

        public string YellowColor { get; set; } = "#fcc525";

        public string PalePrimaryColor { get; set; } = "#dcfcfa";

        public string PaleSecondaryColor { get; set; } = "#f7fafc";

        public string PaleDarkColor { get; set; } = "#c8c8c8";

        public string PaleSuccessColor { get; set; } = "#e3fcf2";

        public string PaleWarningColor { get; set; } = "#fcf0e3";

        public string PaleDangerColor { get; set; } = "#fce3e3";

        public string PaleInfoColor { get; set; } = "#e3f3fc";

        public string PalePinkColor { get; set; } = "#fce3ec";

        public string PalePurpleColor { get; set; } = "#ece3fc";

        public string PaleBrownColor { get; set; } = "#eddcd5";

        public string PaleCyanColor { get; set; } = "#e3fafc";

        public string PaleYellowColor { get; set; } = "#fcf8e3";

        public string DarkSidebarColor { get; set; } = "#242a33";

        public string DarkSidebarAccentColor { get; set; } = "#2b323b";
    }
}
