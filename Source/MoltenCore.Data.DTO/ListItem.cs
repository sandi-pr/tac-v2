using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO
{
    public class ListItem
    {
        public ListItem(string title, object value, string icon = null)
        {
            Title = title;
            Value = value;
            Icon = icon;

            if (icon == null && value is bool)
            {
                bool x = (bool)value;
                if (x)
                {
                    Icon = "fad fa-check-square";
                }
                else
                {
                    Icon = "fad fa-window-close";
                }
            }
        }
        public string Title { get; set; }
        public string Icon { get; set; }
        public object Value { get; set; }

        public List<ListItem> ChildItems { get; set; } = new List<ListItem>();

    }


}
