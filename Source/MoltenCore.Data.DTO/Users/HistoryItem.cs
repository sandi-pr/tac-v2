using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Users
{
    public class HistoryItem : IDataStoreEntity
    {
        public Guid Id { get; set; }
        public string ReferenceId { get; set; }
        public string Type { get; set; }
        public DateTime Date { get; set; }
        public string Group { get; set; }
        public string Name { get; set; }
        public string ViewType { get; set; }
        public string Url { get; set; }
        public string Icon { get; set; }
        public string EntityTitle { get; set; }

        public override string ToString()
        {
            if (EntityTitle != null) { return EntityTitle; }
            if (ViewType == "details") { }
            if (ViewType == "controllerpath") { return Group + " " + Name; }
            if (Type != null && ViewType != null) { return Type + " " + ViewType; }
            return base.ToString();
        }
    }
}
