using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.DataPortability
{
    public class EntityData
    {
        [JsonProperty("I")]
        public Guid Id { get; set; }

        [JsonProperty("K")]
        public string Key { get; set; }

        [JsonProperty("T")]
        public string Type { get; set; }

        [JsonProperty("P")]
        public List<PropertyData> Properties { get; set; } = new List<PropertyData>();

        [JsonProperty("R")]
        public int Ref { get; set; }

        public List<string> Files = new List<string>();

    }
}
