using Microsoft.Extensions.FileProviders;
using MoltenCore.Constants;
using MoltenCore.Attributes;  
using MoltenCore.Constants.Enums;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Text;
using MoltenCore.Web.UI;

namespace MoltenCore.Data
{
    public class CoreData
    {
        public Settings Settings => Settings.Current();

        public MetaPreferences MetaData => MetaPreferences.Current();

        public static class TenantSettings
        {
            public class TenantSettingsRegistration
            {
                public Type Type { get; set; }
                public string DisplayName { get; set; }
                public WebIcon Icon { get; set; }
                public Location Location { get; set; }
            }
            public static List<TenantSettingsRegistration> TenantSettingsTypes { get; set; } = new List<TenantSettingsRegistration>();
            public static void RegisterSettingsType(string name, WebIcon icon,  Type type, Location location)
            {
                TenantSettingsTypes.Add(new TenantSettingsRegistration()
                {
                    DisplayName = name,
                    Icon = icon,
                    Location = location,
                    Type = type
                });
            }

            public enum Location
            {
                TenantAdmin,
                TenantManager,
                Both
            }
        }
        public static class EmailTemplates
        {
            public static string GetResource(string name)
            {
                var assembly = typeof(CoreData).GetTypeInfo().Assembly;
                var embeddedProvider = new EmbeddedFileProvider(assembly);

                using (var stream = embeddedProvider.GetFileInfo(name).CreateReadStream())   
                {
                    var bytes = stream.ReadToByteArray();
                    return Encoding.Default.GetString(bytes);
                }
            }

        }
        public class Themes
        {
            public static Theme CurrentTheme()
            {
                return Current().FirstOrDefault(s => s.Id == Settings.Current().UI.Theme) ?? new Theme();
            }
            private static List<Theme> _current { get; set; }
            public static List<Theme> Current(bool clear = false)
            {
                if (clear) { _current = null; }
                if (_current == null)
                {
                    _current = new List<Theme>();
                    Load();
                }
                return _current;
            }

            private static string ThemePath()
            {
                return Environment.CurrentDirectory + "/core_themes.json";
            }

            private static string ThemeBasePath()
            {
                return AppDomain.CurrentDomain.BaseDirectory + "/wwwroot/_content/MoltenCore.Web.UI/assets/css/app.css";
            }

            private static string ThemeSavePath(Theme theme)
            {
                var dir = AppDomain.CurrentDomain.BaseDirectory + "/wwwroot/assets/css/themes/";
                System.IO.Directory.CreateDirectory(dir);
                return dir + "app-" + theme.Id + ".css";
            }

            public static string ThemeWeb(Theme theme)
            {
                return "/assets/css/themes/" + "app-" + theme.Id + ".css?ref=" + ThemeCssSuffix();
            }

            private static  void Load()
            {
                try
                {
                    var path = ThemePath();
                    var read = System.IO.File.ReadAllText(path);
                    JsonConvert.PopulateObject(read, _current);
                    Save();
                }
                catch (Exception e)
                {
                    var s = e;
                    Save();
                }
            }
            public static int ThemeRevision = 0;
            static DateTime Launched = DateTime.Now;
            public static string ThemeCssSuffix()
            {
                return Launched.ToString("ddMMyyyyHHmmss") + ThemeRevision;
            }
            public static void Save()
            {
                var path = ThemePath();
                ThemeRevision++;
                var json = JsonConvert.SerializeObject(_current, Formatting.Indented);
                System.IO.File.WriteAllText(path, json);
                /*

                foreach(var theme in _current)
                {
                    var baseTheme = System.IO.File.ReadAllText(ThemeBasePath());
                    var defaults = new Theme();
                    foreach(var prop in defaults.GetType().GetProperties().Where(w => w.IsColor()))
                    {
                        var defaultValue = prop.GetValue(defaults) as string;
                        var themeValue = prop.GetValue(theme)  as string;
                        //themeValue = "var(--" + prop.Name.Replace("Color", "").ToLower() + ")";
                        baseTheme = baseTheme.Replace(defaultValue, themeValue);
                    }
                    System.IO.File.WriteAllText(ThemeSavePath(theme), baseTheme);
                }*/
            }

        }

        public class UserProfile
        {

        }
    }
}
