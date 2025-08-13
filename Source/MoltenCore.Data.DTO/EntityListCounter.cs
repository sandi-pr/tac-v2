using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO
{
    public class EntityListCounter
    {
        public string Icon { get; set; }
        public string Name { get; set; }
        public string EntityType { get; set; }
        public CounterType Type { get; set; }
        public List<Row> Rows { get; set; } = new List<Row>();
        public class Row
        {
            public Guid Id { get; set; }
            public string Badge { get; set; }
            public Constants.Enums.ColorType Color { get; set; } = Constants.Enums.ColorType.Danger;

        }

        public enum CounterType
        {
            Entity,
            Photos,
            Attachments,
            Comments,
            Custom,
            Notes,
            People
        }
    }
}
