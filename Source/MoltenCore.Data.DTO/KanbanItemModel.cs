using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Data.DTO.Users;

namespace MoltenCore.Data.DTO
{
    public class KanbanItemModel
    {
        public string Title { get; set; }
        public string Url { get; set; }
        public string Description { get; set; }
        public string Id { get; set; }
        public object Model { get; set; }
        public int Index { get; set; }
        public int? Progress { get; set; }
        public bool LoadActions { get; set; }
        public List<Label> Labels { get; set; } = new List<Label>();
        public List<User> Users { get; set; } = new List<User>();
        public List<EntityImage> Images { get; set; } = new List<EntityImage>();
        public List<Counter> Counters { get; set; } = new List<Counter>();

        public class Counter
        {
            public string Badge { get; set; }
            public string Icon { get; set; }
            public string Help { get; set; }
        }
        public class Label
        {
            public string Title { get; set; }
            public string SubTitle { get; set; }
            public Constants.Enums.ColorType Color { get; set; }
        }
    }
}
