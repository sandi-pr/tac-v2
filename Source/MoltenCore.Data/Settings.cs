using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Users;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading;

namespace MoltenCore.Data
{
    public class SettingsNode { }
    public class Settings 
    {


        [PropMeta(Icon ="fad fa-server")]
        public PlatformSettings Platform { get; set; } = new PlatformSettings();

        [PropMeta(Icon = "fad fa-window-alt")]
        public UISettings UI { get; set; } = new UISettings();

        [PropMeta(Icon = "fad fa-sliders-h")]
        public FeaturesSettings Features { get; set; } = new FeaturesSettings();

        [PropMeta(Icon = "fad fa-shield-alt")]
        public SecuritySettings Security { get; set; } = new SecuritySettings();

        [PropMeta(Icon = "fad fa-globe")]
        public CommunicationSettings Comms { get; set; } = new CommunicationSettings();

        public class PlatformSettings : SettingsNode
        {
            [Required]
            [PropMeta(Group = "General")]
            public string Name { get; set; }

            [Required]
            [PropMeta(Group = "General")]
            public string Owner { get; set; }

            [Required, DataType(DataType.Url)]
            [PropMeta(Group = "General")]
            public string RootUrl { get; set; }

            [DataType(DataType.MultilineText)]
            [PropMeta(Group = "General")]
            public string Description { get; set; }

            public class CurrencySource : IListSource
            {
                public List<ListItem> Items(object session, object context)
                {
                    return new List<ListItem>() {
                       new ListItem(  "Euros, (€)","€"),
                        new ListItem("Pounds Sterling (£)","£"),
                       new ListItem( "US Dollar ($)","$"),
                       new ListItem( "Japanese Yen (¥)", "¥")
                    };
                }
            }

            [ListSource(typeof(CurrencySource))]
            [Required]
            [PropMeta(Group = "Localization")]
            public string Currency { get; set; }



            [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            [PropMeta(Group = "Technical")]
            public bool DebugMode { get; set; }

            [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            [PropMeta(Group = "Technical")]
            public bool MultiTenantMode { get; set; }

            [PropMeta(Group = "Technical")]
            public long MaximumUploadSizeKb { get; set; }




            [PropMeta(Group = "Database")]
            public string ServerHostname { get; set; }
            [PropMeta(Group = "Database")]
            public string DatabaseName { get; set; }
            [PropMeta(Group = "Database")]
            public string DatabaseLogin { get; set; }
            [PropMeta(Group = "Database")]
            [DataType(DataType.Password)]
            public string DatabasePassword { get; set; }
            [PropMeta(Group = "Database")]
            public DatabaseType DatabaseType { get; set; }

            [PropMeta(Group = "Api Keys")]
            public string GoogleMapsApiKey { get; set; }

            [PropMeta(Group = "Data Backup"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            public bool AutoBackup { get; set; }

            [PropMeta(Group = "Data Backup")]
            public BackupFrequency BackupFrequency { get; set; }

            [PropMeta(Group = "Data Backup")]
            public BackupLocation BackupLocation { get; set; }

            [PropMeta(Group = "Data Backup"), DataType(DataType.Time)]
            public DateTime BackupTime { get; set; }

            [PropMeta(Group = "Data Backup")]
            public int MaximumBackups { get; set; }

            [PropMeta(Group = "Data Backup")]
            public string BackupFTPServer { get; set; }

            [PropMeta(Group = "Data Backup")]
            public int BackupFTPPort { get; set; }

            [PropMeta(Group = "Data Backup")]
            public string BackupFTPUser { get; set; }

            [PropMeta(Group = "Data Backup"), DataType(DataType.Password)]
            public string BackupFTPPassword { get; set; }
        }

        public enum BackupFrequency
        {
            Daily,
            Weekly,
            Monthly,
            Yearly
        }

        public enum BackupLocation
        {
            Local,
            FTP
        }

        public class SecuritySettings : SettingsNode
        {
            [Required]
            [DataType(DataType.Password)]
            [PropMeta(Group = "System")]
            public string EncryptionKey { get; set; }

            [PropMeta(Group = "Login & Registration")]
            public double SessionTimeoutHours { get; set; } = 72;
            [PropMeta(Group = "Login & Registration")]
            public int MaxFailedAccessAttempts { get; set; }

            [PropMeta(Group = "Login & Registration")]
            public bool LockoutForFailedAccess { get; set; }

            [PropMeta(Group = "Login & Registration")]
            public TimeSpan DefaultLockoutTimeSpan { get; set; }
            [PropMeta(Group = "Login & Registration")]
            [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            public bool Registration { get; set; }

            [PropMeta(Group = "Login & Registration")]
            [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            public bool SlidingTimeout { get; set; } = true;

            [PropMeta(Group = "Login & Registration")]
            [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            public int MaxUsersAccess { get; set; } = 25;


            [PropMeta(Group = "Password Requirements")]
            public int PasswordRequiredLength { get; set; }


            [PropMeta(Group = "Password Requirements")]
            public int PasswordRequiredUniqueChars { get; set; }

            [BoolStyle(BoolStyle.Styles.YesNo)]
            [PropMeta(Group = "Password Requirements")]
            public bool PasswordRequireDigit { get; set; }

            [BoolStyle(BoolStyle.Styles.YesNo)]
            [PropMeta(Group = "Password Requirements")]
            public bool PasswordRequireLowercase { get; set; }

            [BoolStyle(BoolStyle.Styles.YesNo)]
            [PropMeta(Group = "Password Requirements")]
            public bool PasswordRequireNonAlphanumeric { get; set; }

            [BoolStyle(BoolStyle.Styles.YesNo)]
            [PropMeta(Group = "Password Requirements")]
            public bool PasswordRequireUppercase { get; set; }

            [PropMeta(Group = "Account Confirmation")]
            [BoolStyle(BoolStyle.Styles.YesNo)]
            public bool RequireConfirmedAccount { get; set; }

            [PropMeta(Group = "Account Confirmation")]
            [BoolStyle(BoolStyle.Styles.YesNo)]
            public bool RequireConfirmedEmail { get; set; }

            [PropMeta(Group = "Account Confirmation")]
            [BoolStyle(BoolStyle.Styles.YesNo)]
            public bool RequireConfirmedPhoneNumber { get; set; }


            [PropMeta(Group = "JSON Web Tokens")]
            public bool JWTEnabled { get; set; }
            [PropMeta(Group = "JSON Web Tokens")]
            public string JWTValidAudience { get; set; }
            [PropMeta(Group = "JSON Web Tokens")]
            public string JWTValidIssuer { get; set; }
            [PropMeta(Group = "JSON Web Tokens")]
            public string JWTSecret { get; set; }
            [PropMeta(Group = "JSON Web Tokens")]
            public int JWTExpiresInHours { get; set; } = 12;
            [PropMeta(Group = "JSON Web Tokens")]
            [BoolStyle(BoolStyle.Styles.YesNo)]
            public bool JWTValidateIssuer { get; set; } = true;
            [PropMeta(Group = "JSON Web Tokens")]
            [BoolStyle(BoolStyle.Styles.YesNo)]
            public bool JWTValidateAudience { get; set; } = true;
           
        }

        public class UISettings : SettingsNode
        {
            public class ThemesList : IListSource
            {
                public List<ListItem> Items(object session, object context)
                {
                    return CoreData.Themes.Current().Select(s => new ListItem(s.Name,s.Id)).ToList();
                }
            }

            [PropMeta(Group = "Theme")]
            [ListSource(typeof(ThemesList))]
            public string Theme { get; set; }

            [PropMeta(Group = "Theme")]
            public ThemeType Type { get; set; }

            [PropMeta(Group = "Layouts & Controls")]
            public GuestLayoutType GuestLayout { get; set; }

            [PropMeta(Group = "Layouts & Controls")]
            [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            public bool FullscreenToggle { get; set; }

            [PropMeta(Group = "Layouts & Controls")]
            [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            public bool SidebarCollapse { get; set; }

            [PropMeta(Group = "Layouts & Controls")]
            public AppMenuStyles AppMenuStyle { get; set; }



            [PropMeta(Group = "Layouts & Controls")]
            public bool Breadcrumb { get; set; } = true;
            public enum AppMenuStyles
            {
                Default,
                Collapsed
            }

            [PropMeta(Group = "Layouts & Controls")]
            public PaddingTypes PaddingType { get; set; }

            public enum PaddingTypes
            {
                Default,
                Dense
            }
        }


        public class FeaturesSettings : SettingsNode
        {
            [PropMeta(Group = "Services")]
            [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            public bool AccountingSystem { get; set; }

            [PropMeta(Group = "Data")]
            [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            public bool GlobalSearch { get; set; }

            [PropMeta(Group = "User")]

            [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            public bool Notifications { get; set; }
            [PropMeta(Group = "User")]

            [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            public bool Messaging { get; set; }
            [PropMeta(Group = "User")]

            [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            public bool Calendar { get; set; }
            [PropMeta(Group = "User")]

            //[BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            //public bool Tasks { get; set; }
            //[PropMeta(Group = "User")]

            [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            public bool Social { get; set; }
            [PropMeta(Group = "User")]

            [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            public bool UserDirectory { get; set; }

            [PropMeta(Group = "User")]
            [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            public bool Teams { get; set; }

            [PropMeta(Group = "Data")]
            [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            public bool DynamicObjects { get; set; }

            [PropMeta(Group = "Data")]
            [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            public bool WebCMS { get; set; }

            [PropMeta(Group = "Data")]
            [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            public bool History { get; set; }

        }

        public enum ThemeType
        {
            Light,
            Dark
        }

        public enum GuestLayoutType
        {
            Sidebar,
            Floating
        }

        public enum ThemeColor
        {
            Red,
            Yellow,
            Orange,
            Purple,
            Green,
            Blue,
            Pink
        }

        public class CommunicationSettings : SettingsNode
        {
            [PropMeta(Group = "Email (SMTP)")]
            public string SenderName { get; set; }
            [PropMeta(Group = "Email (SMTP)")]
            [DataType(DataType.EmailAddress)]
            public string FromAddress { get; set; }
            [PropMeta(Group = "Email (SMTP)")]
            public int Port { get; set; }
            [PropMeta(Group = "Email (SMTP)")]
            public string Hostname { get; set; }
            [PropMeta(Group = "Email (SMTP)")]
            public string Username { get; set; }

            [DataType(DataType.Password)]
            [PropMeta(Group = "Email (SMTP)")]
            public string Password { get; set; }

            [BoolStyle(BoolStyle.Styles.EnabledDisabled)]
            [PropMeta(Group = "Email (SMTP)")]
            public bool SSL { get; set; }


            [PropMeta(Group = "SMS (Twilio)")]
            public string TwilioSID { get; set; }
            [PropMeta(Group = "SMS (Twilio)")]
            public string TwilioToken { get; set; }
            [PropMeta(Group = "SMS (Twilio)")]
            public string TwilioNumber { get; set; }
        }

        public Settings() { Platform = new PlatformSettings(); Security = new SecuritySettings(); UI = new UISettings();Comms = new CommunicationSettings(); }

        private static Settings _current;

        public static Settings Current(bool clear = false)
        {
            if (clear) { _current = null; }
            if (_current == null)
            {
                _current = new Settings();
                _current.Load();
            }
            return _current;
        }

        public string SettingsPath()
        {
            return Environment.CurrentDirectory + "/core_settings.json";
        }


        public void Load()
        {
            try
            {
                var path = SettingsPath();
                var read = System.IO.File.ReadAllText(path);
                JsonConvert.PopulateObject(read, this);
                if (Security.EncryptionKey == null)
                {
                    Security.EncryptionKey = Guid.NewGuid().ToString();
                    Save();
                }
            }
            catch (Exception e)
            {
                var s = e;
                Save();
            }
        }

        public void Save()
        {
            var path = SettingsPath();
            var json = JsonConvert.SerializeObject(this, Formatting.Indented);
            System.IO.File.WriteAllText(path, json);
        }

        public string ConnectionString()
        {
            var ret = "";
            var server = Platform.ServerHostname;
            var name = Platform.DatabaseName;
            var user = Platform.DatabaseLogin;
            var password = Platform.DatabasePassword;


            switch (Platform.DatabaseType)
            {
                case DatabaseType.MSSQL:
                    ret = String.Format("Server={0};Database={1};User Id={2};Password={3};", server, name, user, password);
                    break;

                case DatabaseType.MySQL:
                    ret = String.Format("Server={0};Database={1};Uid={2};Pwd={3};default command timeout=999;", server, name, user, password);
                    break;
            }
            return ret;
        }
    }
}
