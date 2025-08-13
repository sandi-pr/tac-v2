using MoltenCore.Attributes;
using System;
using System.Collections.Generic;

namespace MoltenCore.Data
{
    public class CssVar : Attribute
    {
        public string Var { get; set; }
    }
    public class Theme
    {
        public Theme()
        {
        }

        [PropMeta(Group ="Theme Preferences")]
        public string Name { get; set; }

        public string WebUrl
        {
            get
            {
                return CoreData.Themes.ThemeWeb(this);
            }
        }

        [ReadOnly]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Color]
        [PropMeta(Group = "Context Colours")]
        public string PrimaryColor { get; set; } = "#3498db";

        [Color]
        [PropMeta(Group = "Context Colours")]
        public string SecondaryColor { get; set; } = "#e4e7ea";

        [Color]
        [PropMeta(Group = "Context Colours")]
        public string DarkColor { get; set; } = "#465161";

        [Color]
        [PropMeta(Group = "Context Colours")]
        public string SuccessColor { get; set; } = "#15c377";

        [Color]
        [PropMeta(Group = "Context Colours")]
        public string WarningColor { get; set; } = "#faa64b";

        [Color]
        [PropMeta(Group = "Context Colours")]
        public string DangerColor { get; set; } = "#f96868";

        [Color]
        [PropMeta(Group = "Context Colours")]
        public string InfoColor { get; set; } = "#48b0f7";


        [Color]
        [PropMeta(Group = "Standard Colours")]
        public string PinkColor { get; set; } = "#fce3ec";

        [Color]
        [PropMeta(Group = "Standard Colours")]
        public string PurpleColor { get; set; } = "#926dde";

        [Color]
        [PropMeta(Group = "Standard Colours")]
        public string BrownColor { get; set; } = "#8d6658";

        [Color]
        [PropMeta(Group = "Standard Colours")]
        public string CyanColor { get; set; } = "#57c7d4";

        [Color]
        [PropMeta(Group = "Standard Colours")]
        public string YellowColor { get; set; } = "#fcc525";

        [Color]
        [PropMeta(Group = "Standard Colours")]
        public string TealColor { get; set; } = "#20c997";

        [Color]
        [PropMeta(Group = "Standard Colours")]
        public string OrangeColor { get; set; } = "#fd7e14";


        [Color]
        [PropMeta(Group = "Pale Colours")]
        public string PalePrimaryColor { get; set; } = "#dcfcfa";

        [Color]
        [PropMeta(Group = "Pale Colours")]
        public string PaleSecondaryColor { get; set; } = "#f7fafc";

        [Color]
        [PropMeta(Group = "Pale Colours")]
        public string PaleDarkColor { get; set; } = "#c8c8c8";

        [Color]
        [PropMeta(Group = "Pale Colours")]
        public string PaleTealColor { get; set; } = "#c8c8c8";

        [Color]
        [PropMeta(Group = "Pale Colours")]
        public string PaleOrangeColor { get; set; } = "#c8c8c8";

        [Color]
        [PropMeta(Group = "Pale Colours")]
        public string PaleSuccessColor { get; set; } = "#e3fcf2";

        [Color]
        [PropMeta(Group = "Pale Colours")]
        public string PaleWarningColor { get; set; } = "#fcf0e3";

        [Color]
        [PropMeta(Group = "Pale Colours")]
        public string PaleDangerColor { get; set; } = "#fce3e3";

        [Color]
        [PropMeta(Group = "Pale Colours")]
        public string PaleInfoColor { get; set; } = "#e3f3fc";


        [Color]
        [PropMeta(Group = "Pale Colours")]
        public string PalePinkColor { get; set; } = "#fce3ec";

        [Color]
        [PropMeta(Group = "Pale Colours")]
        public string PalePurpleColor { get; set; } = "#ece3fc";

        [Color]
        [PropMeta(Group = "Pale Colours")]
        public string PaleBrownColor { get; set; } = "#eddcd5";

        [Color]
        [PropMeta(Group = "Pale Colours")]
        public string PaleCyanColor { get; set; } = "#e3fafc";

        [Color]
        [PropMeta(Group = "Pale Colours")]
        public string PaleYellowColor { get; set; } = "#fcf8e3";

        [Color]
        [PropMeta(Group = "Pale Colours")]
        public string DarkSidebarColor { get; set; } = "#242a33";

        [Color]
        [PropMeta(Group = "Pale Colours")]
        public string DarkSidebarAccentColor { get; set; } = "#2b323b";

    }
}
