using MoltenCore.Constants.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Web.UI.ViewModels
{
    public class Button
    {
        public Button(string title, string url)
        {
            Title = title;
            Url = url;
        }

        public Button(WebIcon icon, string url)
        {
            Icon = icon;
            Url = url;
        }

        public string Title { get; set; }
        public WebIcon Icon { get; set; }
        public string Url { get; set; }
        public string Click { get; set; }
        public Action Action { get; set; }
        public string Help { get; set; }
        public ColorType Color { get; set; } = ColorType.Primary;
    }
}
