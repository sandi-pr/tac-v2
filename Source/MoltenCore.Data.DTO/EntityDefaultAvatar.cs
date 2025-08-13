using MoltenCore.Constants.Enums;
using MoltenCore.Web.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO
{
    public class EntityDefaultAvatar
    {
        public string Initials { get; set; }
        public WebIcon Icon { get; set; }
        public ColorType Background { get; set; } = ColorType.Primary;
        public bool LoadImage { get; set; } = true;
        public ColorType? StatusIndicator { get; set; }
    }
}
