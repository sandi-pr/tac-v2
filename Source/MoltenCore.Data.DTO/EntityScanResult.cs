using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO
{
    public class EntityScanResults
    {
        public List<Item> Items { get; set; } = new List<Item>();
        public bool ShowMessage { get; set; }
        public string Message { get; set; }
        public string Title { get; set; }
        public class Item
        {
            public Guid Id { get; set; }
            public string Type { get; set; }
            public string Description { get; set; }
            public ActionType Action { get; set; }
        }

        public enum ActionType
        {
            ViewDetails,
            EntityAction,
            ServerAction
        }
    }
}
