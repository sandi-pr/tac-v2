using System;
using System.Collections.Generic;

namespace MoltenCore.Web.UI.Navigation
{
    public class MenuItem
    {
        public string Name { get; set; }
        public string Href { get; set; }
        public string Tooltip { get; set; }
        public string OnClick { get; set; }
        public Action BlazorClick { get; set; }
        public string Color { get; set; }
        public string Icon { get; set; }
        public string Roles { get; set; }
        public bool RequiresAuthentication { get; set; }
        public UIContext UI { get; set; }
        public ItemType Type {get;set;}
        public bool Disabled { get; set; }
        public string DisabledMessage { get; set; }
        public bool IsActive
        {
            get
            {
                if (Href == UI.RequestPath) { return true; }
                return false;
            }
        }

        public enum ItemType
        {
            Button,
            Divider
        }

        public MenuItem(UIContext ui)
        {
            UI = ui;
        }

        public List<MenuItem> MenuItems { get; set; }
    }
}
