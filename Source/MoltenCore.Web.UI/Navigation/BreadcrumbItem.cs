using System;
using System.Linq;

namespace MoltenCore.Web.UI.Navigation
{
    public class BreadcrumbItem
    {
        public string Name { get; set; }
        public string Href { get; set; }

        public BreadcrumbItem(string name, string href)
        {
            Name = name;
            Href = href;
        }
    }
}
