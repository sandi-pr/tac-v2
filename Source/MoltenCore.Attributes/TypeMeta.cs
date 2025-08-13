using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using MoltenCore.Constants.Enums;

namespace MoltenCore.Attributes
{
    public class SystemType : Attribute
    {
        public static bool Is(Type type)
        {
            return type.GetCustomAttribute(typeof(SystemType)) != null;
        }

        public static bool Is(object ob)
        {
            return Is(ob.GetType()); 
        }
    }

    public class TypeMetaPreference
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public string Type { get; set; }

        internal object GetValue(PropertyInfo prop)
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

            if (prop.PropertyType == typeof(AutoNav))
            {
                return Enum.Parse(typeof(AutoNav), Value);
            }

            if (prop.PropertyType.IsEnum)
            {
                return Enum.Parse(prop.PropertyType, Value);
            }

            if (prop.PropertyType == typeof(CoreController))
            {
                return Enum.Parse(typeof(CoreController), Value);
            }

            if (prop.PropertyType == typeof(string))
            {
                return Value;
            }

            return null;
        }
    }

    public static class TypeMetaExtensions
    {
        public static TypeMeta Meta(this Type type, bool forceReload = false)
        {
            return TypeMeta.Get(type,  forceReload);
        }

        public static string AllEditPropertyNames(this object ds)
        {
            var t = ds.GetType();
            var propsa = t.GetProperties().ToList();
            if (t.BaseType.Name == "BaseEntity") { propsa.AddRange(t.BaseType.GetProperties()); }
            var derp = propsa.Select(s => new { prop = s.Name, meta = s.Meta() });
            var props = propsa.Where(w => w.Meta().ShowOnEdit);
            if(props.Count() == 0)
            {
                props = t.GetProperties();
            }
            return String.Join(",", props.Select(s => s.Name));
        }
        public static string AllCreatePropertyName(this object ds)
        {
            var t = ds.GetType();
            var propsa = t.GetProperties().ToList();
            if (t.BaseType.Name == "BaseEntity") { propsa.AddRange(t.BaseType.GetProperties()); }
            var derp = propsa.Select(s => new { prop = s.Name, meta = s.Meta() });
            var props = propsa.Where(w => w.Meta().ShowOnCreate);
            if (props.Count() == 0)
            {
                props = t.GetProperties();
            }
            return String.Join(",", props.Select(s => s.Name));
        }

    }
    public class TypeMeta : Attribute
    {
        [PropMeta(Preferencable = false)]
        public bool Preferencable { get; set; } = false;
        [PropMeta(Preferencable =false)]
        public static int ActiveCount { get; set; }
        public static object _countlock = new object();
        public TypeMeta()
        {
            Icon = "fad fa-cube";
            lock (_countlock) { ActiveCount++; }
            Color = "#3498db";
            AutoNav = AutoNav.All;
            CoreController = CoreController.All;
        }
        private Type Type { get; set; }
        public static Func<List<TypeMetaPreference>> Preferences;
        public static ConcurrentDictionary<Type, TypeMeta> MetaCache = new ConcurrentDictionary<Type, TypeMeta>();

        public static object _lock = new object();
        public static TypeMeta Get(Type type, bool forceReload = false)
        {
            lock(_lock)
            {
                if(!forceReload)
                {
                    if (MetaCache.ContainsKey(type)) { return MetaCache[type]; }
                }
                var attr = type.GetCustomAttribute(typeof(TypeMeta), false) as TypeMeta;
                if (attr == null) { attr = new TypeMeta(); }
                attr.Type = type;
                MetaCache[type] = attr;

                if (String.IsNullOrEmpty(attr.Name))
                {
                    attr.Name = type.Name.AddSpaces();
                }

                if (String.IsNullOrEmpty(attr.Plural))
                {
                    attr.Plural = type.Name.AddSpaces() + "s";
                }

               // attr.BindPreferences(type);

                return attr;
            }
        }


        public void BindPreferences(Type type)
        {
            if (type == null) { return; }
            var props = this.GetType().GetProperties().ToList();
            foreach(var prop in props.Where(w => w.Name != "Preferences"))
            {
                if(Preferences != null)
                {
                    var pref = Preferences().Where(w =>  w.Type == type.Name && w.Name == prop.Name).FirstOrDefault();
                    if(pref != null)
                    {
                        var val = pref.GetValue(prop);
                        if (val != null)
                        {
                            prop.SetValue(this, val);
                        }
                    }
                }
            }
        }

        [PropMeta(Group = "General")]
        public string Name
        {
            get { return (string)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.Name)), _Name); }
            set { _Name = value; }
        }
        string _Name;

        [PropMeta(Group = "General")]
        public string BeforeCreateEntity
        {
            get { return (string)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.BeforeCreateEntity)), _BeforeCreateEntity); }
            set { _BeforeCreateEntity = value ?? null; }
        }
        string _BeforeCreateEntity;









        [PropMeta(Group = "General", Icon = "fad fa-tags")]
        public string Plural
        {
            get { return (string)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.Plural)), _Plural); }
            set { _Plural = value; }
        }
        string _Plural;

        //General         
        [PropMeta(Group = "General",Preferencable = false)]
        public string App
        {
            get { return (string)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.App)), _App); }
            set { _App = value; }
        }
        string _App;






        [PropMeta(Group = "General", Preferencable = false),Icon]
        public string AppIcon
        {
            get { return (string)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.AppIcon)), _AppIcon); }
            set { _AppIcon = value; }
        }
        string _AppIcon;








        









        [PropMeta(Group = "General", Icon ="fad fa-info-square")]
        public string Description
        {
            get { return (string)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.Description)), _Description); }
            set { _Description = value; }
        }
        string _Description;









        [PropMeta(Group = "General", Icon = "fad fa-circle"), Icon]
        public string Icon
        {
            get { return (string)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.Icon)), _Icon); }
            set { _Icon = value; }
        }
        string _Icon;









        [PropMeta(Group = "General"),Color]
        public string Color
        {
            get { return (string)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.Color)), _Color); }
            set { _Color = value; }
        }
        string _Color;









        [PropMeta(Group = "General",Preferencable =false)]
        public string AutoSortBy
        {
            get { return (string)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.AutoSortBy)), _AutoSortBy); }
            set { _AutoSortBy = value; }
        }
        string _AutoSortBy = "Ref";





 

        [PropMeta(Group = "General", Preferencable = false)]
        public bool SortDescending
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.SortDescending)), _SortDescending); }
            set { _SortDescending = value; }
        }
        bool _SortDescending;







        // Navigation
        [PropMeta(Group = "UI / UX", Icon = "fad fa-browser")]
        public SizeType ModalFormSize
        {
            get { return (SizeType)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.ModalFormSize)), _ModalFormSize); }
            set { _ModalFormSize = value; }
        }
        SizeType _ModalFormSize = SizeType.Large;







        // Navigation
        [PropMeta(Group = "Navigation", Preferencable = false)]
        public CoreController CoreController
        {
            get { return (CoreController)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.CoreController)), _CoreController); }
            set { _CoreController = value; }
        }
        CoreController _CoreController;









        [PropMeta(Group = "Navigation", Preferencable = false)]
        public AutoNav AutoNav
        {
            get { return (AutoNav)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.AutoNav)), _AutoNav); }
            set { _AutoNav = value; }
        }
        AutoNav _AutoNav;







        //Features
        [PropMeta(Group = "Features", Icon = "fad fa-key"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool GranularPermissions
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.GranularPermissions)), _GranularPermissions); }
            set { _GranularPermissions = value; }
        }
        bool _GranularPermissions;

        [PropMeta(Group = "Features", Icon = "fad fa-archive"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool Archivable
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.Archivable)), _Archivable); }
            set { _Archivable = value; }
        }
        bool _Archivable;









        [PropMeta(Group = "Plugins", Icon ="fad fa-paperclip"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool Attachments
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.Attachments)), _Attachments); }
            set { _Attachments = value; }
        }
        bool _Attachments;









        [PropMeta(Group = "Plugins", Icon = "fad fa-comments")]
        public bool Comments
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.Comments)), _Comments); }
            set { _Comments = value; }
        }
        bool _Comments;


        [PropMeta(Group = "Plugins", Icon = "fad fa-comments")]
        public bool ShowCommentsOnInfo
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.ShowCommentsOnInfo)), _ShowCommentsOnInfo); }
            set { _ShowCommentsOnInfo = value; }
        }
        bool _ShowCommentsOnInfo;







        [PropMeta(Group = "Plugins", Icon = "fad fa-columns")]
        public bool Kanban
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.Kanban)), _Kanban); }
            set { _Kanban = value; }
        }
        bool _Kanban;
        
        
        [PropMeta(Group = "Plugins", Icon = "fad fa-th")]
        public bool Grid
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.Grid)), _Grid); }
            set { _Grid = value; }
        }
        bool _Grid;


        [PropMeta(Group = "Plugins", Icon = "fad fa-columns")]
        public bool Gantt
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.Gantt)), _Gantt); }
            set { _Gantt = value; }
        }
        bool _Gantt;







        [PropMeta(Group = "Plugins", Icon = "fad fa-user-plus")]
        public bool UserTagging
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.UserTagging)), _UserTagging); }
            set { _UserTagging = value; }
        }
        bool _UserTagging;








        [PropMeta(Group = "Features", Preferencable = false)]
        public bool SoftDelete
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.SoftDelete)), _SoftDelete); }
            set { _SoftDelete = value; }
        }
        bool _SoftDelete;







        [PropMeta(Group = "Plugins", Icon = "fad fa-sticky-note")]
        public bool Notes
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.Notes)), _Notes); }
            set { _Notes = value; }
        }
        bool _Notes;









        [PropMeta(Group = "Features", Icon = "fad fa-search"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool GlobalSearch
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.GlobalSearch)), _GlobalSearch); }
            set { _GlobalSearch = value; }
        }
        bool _GlobalSearch;







        [PropMeta(Group = "Plugins", Icon = "fad fa-tachometer"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool Dashboard
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.Dashboard)), _Dashboard); }
            set { _Dashboard = value; }
        }
        bool _Dashboard;









        [PropMeta(Group = "Plugins", DisplayName = "Info", Icon = "fad fa-info-square"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool ShowInfoPanel
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.ShowInfoPanel)), _ShowInfoPanel); }
            set { _ShowInfoPanel = value; }
        }
        bool _ShowInfoPanel = true;





 



        [PropMeta(Group = "Data Management", DisplayName = "Deletions", Icon = "fad fa-trash"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool CanBeDeleted
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.CanBeDeleted)), _CanBeDeleted); }
            set { _CanBeDeleted = value; }
        }
        bool _CanBeDeleted = true;







        [PropMeta(Group = "Data Management", DisplayName = "Editing", Icon = "fad fa-edit"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool CanBeEdited
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.CanBeEdited)), _CanBeEdited); }
            set { _CanBeEdited = value; }
        }
        bool _CanBeEdited = true;









        [PropMeta(Group = "Data Management", DisplayName = "Creation", Icon = "fad fa-asterisk"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool CanBeCreated
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.CanBeCreated)), _CanBeCreated); }
            set { _CanBeCreated = value; }
        }
        bool _CanBeCreated = true;









        [PropMeta(Group = "Plugins",DisplayName = "History", Icon ="fad fa-clock"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool AuditTrail
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.AuditTrail)), _AuditTrail); }
            set { _AuditTrail = value; }
        }
        bool _AuditTrail = true;











        [PropMeta(Group = "Plugins", Icon = "fad fa-tasks"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool Tasks
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.Tasks)), _Tasks); }
            set { _Tasks = value; }
        }
        bool _Tasks;










        [PropMeta(Group = "Features", Preferencable = false), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool AdminType
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.AdminType)), _AdminType); }
            set { _AdminType = value; }
        }
        bool _AdminType = true;







        [PropMeta(Group = "UI / UX", DisplayName = "No Details Screen", Icon = "fad fa-ban"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool DisableDetailsPage
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.DisableDetailsPage)), _DisableDetailsPage); }
            set { _DisableDetailsPage = value; }
        }
        bool _DisableDetailsPage;







        [PropMeta(Group = "Features", Icon = "fad fa-qrcode"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool QRCode
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.QRCode)), _QRCode); }
            set { _QRCode = value; }
        }
        bool _QRCode;







        [PropMeta(Group = "Plugins", Icon = "fad fa-image"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool Photos
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.Photos)), _Photos); }
            set { _Photos = value; }
        }
        bool _Photos;






        [PropMeta(Group = "Features", Icon = "fad fa-bell"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool Notifications
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.Notifications)), _Notifications); }
            set { _Notifications = value; }
        }
        bool _Notifications;







        [PropMeta(Group = "Features", Icon = "fad fa-user-circle"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool Avatar
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.Avatar)), _Avatar); }
            set { _Avatar = value; }
        }
        bool _Avatar;







        [PropMeta(Group = "Features",Preferencable =false, Icon = "fad f-list")]
        public ListingViewDisplayMode DefaultListingDisplayMode
        {
            get { return (ListingViewDisplayMode)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.DefaultListingDisplayMode)), _DefaultListingDisplayMode); }
            set { _DefaultListingDisplayMode = value; }
        }
        ListingViewDisplayMode _DefaultListingDisplayMode;







        [PropMeta(Group = "Data Management", DisplayName = "Exporting", Icon = "fad fa-download")]
        public bool CanBeExported
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.CanBeExported)), _CanBeExported); }
            set { _CanBeExported = value; }
        }
        bool _CanBeExported = true;







        [PropMeta(Group = "Data Management", DisplayName = "Importing", Icon = "fad fa-upload")]
        public bool CanBeImported
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.CanBeImported)), _CanBeImported); }
            set { _CanBeImported = value; }
        }
        bool _CanBeImported;







        [PropMeta(Group = "Plugins",DisplayName ="Communications", Icon = "fad fa-bullhorn")]
        public bool Comms
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.Comms)), _Comms); }
            set { _Comms = value; }
        }
        bool _Comms;







        [PropMeta(Group = "Features", Icon = "fad fa-play")]
        public bool Automation
        {
            get { return (bool)TypePreferenceItem.GetPreference(Type, typeof(TypeMeta).GetProperty(nameof(TypeMeta.Automation)), _Automation); }
            set { _Automation = value; }
        }
        bool _Automation;







        public string CreateForm()
        {
            var props = Type.GetProperties().Where(w => w.Meta().ShowOnCreate);
            return String.Join(",", props.Select(s => s.Name));
        }
        public string InfoForm()
        {
            var props = Type.GetProperties().Where(w => w.Meta().ShowOnInfo);
            return String.Join(",", props.Select(s => s.Name));
        }
        public string DetailsForm()
        {
            var props = Type.GetProperties().Where(w => w.Meta().ShowOnEdit);
            return String.Join(",", props.Select(s => s.Name));
        }
        public string TableForm()
        {
            var propsa = Type.GetProperties().ToList();
            if (Type.BaseType.Name == "BaseEntity") { propsa.AddRange(Type.BaseType.GetProperties()); }
            var derp = propsa.Select(s => new { prop = s.Name, meta = s.Meta() });
            var props = propsa.Where(w => w.Meta().ShowOnTable).OrderBy(o => o.Meta().TableIndex);
            return String.Join(",", props.Select(s => s.Name));
            //var props = Type.GetProperties().Where(w => w.Name != "Owner" && w.Name != "Ref" && w.Name != "Meta" && w.Name != "Created" && w.Name != "LastUpdated" && w.Name != "Id");
            // props = props.Where(w => !w.IsTextArea() && !w.IsHtml() && !w.IsFileUpload() && !w.IsPassword() && !w.IsColor() && !w.Isbool());
            // return String.Join(",", props.Select(s => s.Name));
        }

        public string ListForm()
        {
            var propsa = Type.GetProperties().ToList();
            if (Type.BaseType.Name == "BaseEntity") { propsa.AddRange(Type.BaseType.GetProperties()); }
            var derp = propsa.Select(s => new { prop = s.Name, meta = s.Meta() });
            var props = propsa.Where(w => w.Meta().ShowOnList).OrderBy(o => o.Meta().TableIndex);
            var ret = String.Join(",", props.Select(s => s.Name));
            if(ret == "")
            {
                ret = TableForm();
            }
            return ret;
            //var props = Type.GetProperties().Where(w => w.Name != "Owner" && w.Name != "Ref" && w.Name != "Meta" && w.Name != "Created" && w.Name != "LastUpdated" && w.Name != "Id");
            // props = props.Where(w => !w.IsTextArea() && !w.IsHtml() && !w.IsFileUpload() && !w.IsPassword() && !w.IsColor() && !w.Isbool());
            // return String.Join(",", props.Select(s => s.Name));
        }

        public string TableOptionalForm()
        {
            var props = Type.GetProperties().Where(w => w.Meta().AllowOnTable).ToList();
            if(props.Where(w => w.DeclaringType != Type).Count() == props.Count())
            {
                props.AddRange(Type.GetProperties().Where(w => w.Meta().ShowOnCreate || w.Meta().ShowOnEdit).Where(w => !w.IsHtml() && !w.IsTextArea()));
            }
            return String.Join(",", props.Select(s => s.Name));
            //var props = Type.GetProperties().Where(w => w.Name != "Owner" && w.Name != "Ref" && w.Name != "Meta" && w.Name != "Created" && w.Name != "LastUpdated" && w.Name != "Id");
            // props = props.Where(w => !w.IsTextArea() && !w.IsHtml() && !w.IsFileUpload() && !w.IsPassword() && !w.IsColor() && !w.Isbool());
            // return String.Join(",", props.Select(s => s.Name));
        }
        //public string TableOptionalFormBeforeCreate() {
        //    var propsa = Type.Attributes;
        //    if (Type.BaseType.Name == "BaseEntity") { propsa.AddRange(Type.BaseType.GetProperties()); }
        //    return String.Join(",", props.Select(s => s.Name));
        //}
    }
}