using MoltenCore.Constants.Enums;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Attributes
{
    public enum PreferenceLevel
    {
        System,
        Tenant,
        Organisation,
        User,
    }
    public class TypePreferenceItem
    {
        static Dictionary<string, List<TypePreferenceItem>> PreferenceItems = new Dictionary<string, List<TypePreferenceItem>>();
        static bool HasSetup = false;

        public static void Setup()
        {
            Load();
            HasSetup = true;
        }
        public class PrefSaveClass
        {
            public string Type { get; set; }
            public List<TypePreferenceItem> Items { get; set; }
        }
        static object locker = new object();
        public static void Save()
        {
            lock (locker)
            {
                try
                {
                    var path = System.IO.Directory.CreateDirectory(Environment.CurrentDirectory + "//Preferences//");
                    foreach (var item in PreferenceItems)
                    {
                        var c = new PrefSaveClass() { Type = item.Key, Items = item.Value };
                        var json = JsonConvert.SerializeObject(c);
                        System.IO.File.WriteAllText(Environment.CurrentDirectory + "//Preferences" + "//" + item.Key + "_Type.json", json);
                    }
                }
                catch { }
            }
        }

        public static void Load()
        {
            lock (locker)
            {
                try
                {
                    var path = System.IO.Directory.CreateDirectory(Environment.CurrentDirectory + "//Preferences//");
                    foreach(var file in System.IO.Directory.EnumerateFiles(Environment.CurrentDirectory + "//Preferences//").Where(w => w.EndsWith("_Type.json")))
                    {
                        var json = System.IO.File.ReadAllText(file);
                        try
                        {
                            var o = JsonConvert.DeserializeObject<PrefSaveClass>(json);
                            PreferenceItems[o.Type] = o.Items;
                        }
                        catch { }
                    }
                }
                catch { }
            }
        }
       

        public static void SetPreference(Type type, PropertyInfo prop, object value, PreferenceLevel level)
        {
            if (!HasSetup) { Setup(); }
            var current = Core.Current;
            var tenant = current.Tenant;
            var user = current.User;
            var org = current.Organisation;
            var language = current.Language;

            if (!PreferenceItems.ContainsKey(type.FullName))
            {
                PreferenceItems[type.FullName] = new List<TypePreferenceItem>();
            }
            TypePreferenceItem item = null;
            var entry = PreferenceItems[type.FullName];

            switch (level)
            {
                case PreferenceLevel.Tenant:
                    item = entry.FirstOrDefault(f => f.Tenant == tenant.Id && f.Property == prop.Name);
                    break;
                case PreferenceLevel.User:
                    item = entry.FirstOrDefault(f => f.User == user.Id && f.Property == prop.Name);
                    break;
                case PreferenceLevel.Organisation:
                    item = entry.FirstOrDefault(f => f.Tenant == tenant.Id && f.Property == prop.Name);
                    break;
                case PreferenceLevel.System:
                    item = entry.FirstOrDefault(f => f.Tenant == null && f.User == null && f.Organisation == null && f.Property == prop.Name);
                    break;
            }

            if (item == null)
            {
                item = new TypePreferenceItem() { Property = prop.Name, PropertyType = prop.PropertyType.Name };
                entry.Add(item);
                switch (level)
                {
                    case PreferenceLevel.Tenant:
                        item.Tenant = tenant.Id;
                        break;
                    case PreferenceLevel.User:
                        item.User = user.Id;
                        break;
                    case PreferenceLevel.Organisation:
                        item.Organisation = org.Id;
                        break;
                }
            }

            item.Value = value?.ToString();
            Save();
        }

        
        public static object GetPreference(Type type, PropertyInfo prop, object defaultValue, PreferenceLevel? level = null)
        {
            if (type == null) { return defaultValue;}
            if (!HasSetup) { Setup(); }
            var tenant = Core.Current.Tenant;
            var user = Core.Current.User;
            var org = Core.Current.Organisation;
            var language = Core.Current.Language;

            if (PreferenceItems.ContainsKey(type.FullName))
            {
                TypePreferenceItem item = null;
                var entry = PreferenceItems[type.FullName];


                //check for user specific
                if (level == null || level == PreferenceLevel.User)
                {
                    if (user != null)
                    {
                        item = entry.FirstOrDefault(f => f.User == user.Id && f.Property == prop.Name);
                    }
                }

                //check for organisation specific 
                if(level == null || level == PreferenceLevel.Organisation)
                {
                    if(org != null && item == null)
                    {
                        item = entry.FirstOrDefault(f => f.Organisation == org.Id && f.Property == prop.Name);
                    }
                }

                //check for tenant specific
                if (level == null || level == PreferenceLevel.Tenant)
                {
                    if (tenant != null && item == null)
                    {
                        item = entry.FirstOrDefault(f => f.Tenant == tenant.Id && f.Property == prop.Name);
                    }
                }

                //check for tenant specific
                if (level == null || level == PreferenceLevel.System)
                {
                    if (item == null)
                    {
                        item = entry.FirstOrDefault(f => f.Tenant == null && f.User == null && f.Organisation == null && f.Property == prop.Name);
                    }
                }

                if(level != null)
                {
                    if (item == null) { return null; }
                    return item.GetValue(prop);
                }

                //get language
                if (item != null)
                {
                    var val = item.GetValue(prop);
                    if(prop.GetCustomAttribute<Translate>() != null)
                    {

                    }
                    return val;
                }
            }

            return defaultValue;
        }


        public string PropertyType { get; set; }
        public string Property { get; set; }
        public string Value { get; set; }
        public Guid? Organisation { get; set; }
        public Guid? Tenant { get; set; }
        public string User { get; set; }

        public object GetValue(PropertyInfo prop)
        {
            if (Value == null) { return null; }
            if (prop.PropertyType == typeof(bool))
            {
                return bool.Parse(Value);
            }

            if (prop.PropertyType == typeof(int))
            {
                return int.Parse(Value);
            }

            if (prop.PropertyType == typeof(double))
            {
                return double.Parse(Value);
            }

            if (prop.PropertyType == typeof(float))
            {
                return float.Parse(Value);
            }

            if (prop.PropertyType.IsEnum)
            {
                return Enum.Parse(prop.PropertyType, Value);
            }

            if (prop.PropertyType == typeof(string))
            {
                return Value;
            }

            return null;
        }
    }
}
