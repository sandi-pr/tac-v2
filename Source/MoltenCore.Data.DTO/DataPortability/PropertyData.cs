using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.DataPortability
{
    public class PropertyData
    {
        [JsonProperty("N")]
        public string Name { get; set; }

        [JsonProperty("T")]
        public StorageType Type { get; set; }

        [JsonProperty("V")]
        public string Value { get; set; }

        public enum StorageType
        {
            String,
            Json
        }
    }
}
