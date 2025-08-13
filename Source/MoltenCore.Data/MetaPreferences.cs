using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO.Users;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MoltenCore.Data
{
    public class MetaPreferences
    { 
        public MetaPreferences() { }

        private static MetaPreferences _current;

        public static MetaPreferences Current(bool clear = false)
        {
            if (clear) { _current = null; }
            if (_current == null)
            {
                _current = new MetaPreferences();
                _current.Load();
            }
            return _current; 
        }

        public string StoragePath()
        {
            return Environment.CurrentDirectory + "/core_meta.json";
        }


        public void Load()
        {
            try
            {
                var path = StoragePath();
                var read = System.IO.File.ReadAllText(path);
                JsonConvert.PopulateObject(read, this);
            }
            catch (Exception e)
            {
                var s = e;
                Save();
            }
        }

        public void Save()
        {
            var path = StoragePath();
            var json = JsonConvert.SerializeObject(this, Formatting.Indented);
            System.IO.File.WriteAllText(path, json);
        }

        public List<TypeMetaPreference> Types { get; set; } = new List<TypeMetaPreference>();
        public List<PropMetaPreference> Properties { get; set; } = new List<PropMetaPreference>();
    }
}
