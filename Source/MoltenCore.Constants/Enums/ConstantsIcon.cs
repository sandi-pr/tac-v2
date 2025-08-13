using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Constants.Enums
{
    public class ConstantsIcon : Attribute
    {
        public ConstantsIcon(string icon) { Icon = icon; }
        public string Icon { get; set; }
    }
}
