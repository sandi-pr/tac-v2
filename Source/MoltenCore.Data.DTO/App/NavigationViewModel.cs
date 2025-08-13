using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Data.DTO.App
{
    public class NavigationViewModel
    {
        public List<App> Apps { get; set; } = new List<App>();
        public class App
        {
            public string Title { get; set; }
            public List<Item> Items { get; set; } = new List<Item>();
            public class Item
            {
                public string Title { get; set; }
                public string Icon { get; set; }
                public string DataType { get; set; }
            }

        }

    }
}
