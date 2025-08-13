using MoltenCore.Constants.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO
{
    public class EntityStage
    {
        public EntityStage() { }
        public EntityStage(string name, string icon,  bool complete,string help = null, ColorType color = ColorType.Dark)
        {
            Name = name;
            Complete = complete;
            Color = color;
            Icon = icon;
            Help = help;
        }
        public string Name { get; set; }
        public string Help { get; set; }
        public string Icon { get; set; }
        public ColorType Color { get; set; }
        public ColorType? SuccessOverrideBGColor { get; set; }
        public bool Complete { get; set; }
        public bool Current { get; set; }

        public string GetIcon()
        {
            return Icon;
            return (Complete && Current) ? "fad fa-check" : Icon;
        }

        public string CompleteClass()
        {
            return Complete ? "complete" : "";
        }

        public string GetCircleColor()
        {
            return "bg-" + Color.ToString().ToLower();
        }

        public string GetBGColor()
        {
            if (Complete && SuccessOverrideBGColor != null) { return "bg-" + SuccessOverrideBGColor.ToString().ToLower(); }
            if (Complete && !Current) { return "bg-info"; }
            if (Complete && Current) { return "bg-success"; }
            return "";
        }
    }
}
