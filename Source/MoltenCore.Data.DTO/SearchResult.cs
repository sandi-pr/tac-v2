using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO
{
    public class SearchResult
    {
        public string Title { get; set; }
        public string Icon { get; set; }
        public string Type { get; set; }
        public string Url { get; set; }
        public string TypeName { get; set; }

        public List<ResultDataEntry> Data { get; set; } = new List<ResultDataEntry>();

        public class ResultDataEntry
        {
            public string Name { get; set; }
            public string Value { get; set; }
            public string Icon { get; set; }
        }
    }
}
