using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace MoltenCore.Attributes
{
    interface IPropMeta
    {
         bool ShowOnTable { get; set; }
         bool ShowOnCreate { get; set; }
         bool ShowOnEdit { get; set; }
         bool GlobalSearch { get; set; }
         bool ShowOnInfo { get; set; }
         string Icon { get; set; }
         string DisplayName { get; set; }
         string DefaultValue { get; set; }
         string Group { get; set; }

         bool NavTab { get; set; } 
         string NavTableFields { get; set; }
         bool CanAddNav { get; set; } 
         bool CanDeleteNav { get; set; } 
         string Help { get; set; }
    }


    public class PropMetaPreference
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public string Type { get; set; }
        public string TypeProperty { get; set; }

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

    public interface IMapIconProvider
    {
        MapIconProvider.IconStyle Provide(object session, object model);
    }
    public class Parent : Attribute
    {

    }


    public class WeightMeasurement : Attribute
    {
        public WeightMeasurementTypes Type { get; set; }
        public WeightMeasurement(WeightMeasurementTypes type)
        {
            Type = type;
        }
    }
    public class SizeMeasurement : Attribute
    {
        public SizeMeasurementTypes Type { get; set; }
        public SizeMeasurement(SizeMeasurementTypes type)
        {
            Type = type;
        }
    }
    public class MapIconProvider : Attribute
    {
        public class IconStyle
        {
            public ColorType Color { get; set; }
            public string Icon { get; set; }
            public string Image { get; set; }
        }
        public MapIconProvider()
        {

        }
       public  Type Provider { get; set; }
        public MapIconProvider(Type providerClass)
        {
            Provider = providerClass;
        }
        public ColorType Color { get; set; }
        public string Icon { get; set; }

        public MapIconProvider(ColorType color, string icon)
        {
            Color = color;
            Icon = icon;
        }

        public string Image { get; set; }
        public MapIconProvider(string image)
        {
            Image = image;
        }

        public IconStyle Provide(object session, object model)
        {
            if (Image != null)
            {
                return new IconStyle() { Image = Image };
            }
            if (Icon != null)
            {
                return new IconStyle() { Icon = Icon, Color = Color };
            }
            if(Provider != null)
            {
                var i = Activator.CreateInstance(Provider) as IMapIconProvider;
                return i.Provide(session, model);
            }
            return null;
        }
    }

    public static class PropMetaMetaExtensions
    {
        public static PropMeta Meta(this PropertyInfo prop, bool forceReload = false)
        {
            return PropMeta.Get(prop, forceReload);
        }

        internal static string AddSpaces(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;
            StringBuilder newText = new StringBuilder(text.Length * 2);
            newText.Append(text[0]);
            for (int i = 1; i < text.Length; i++)
            {
                if (char.IsUpper(text[i]))
                    if ((text[i - 1] != ' ' && !char.IsUpper(text[i - 1])) ||
                        (char.IsUpper(text[i - 1]) &&
                         i < text.Length - 1 && !char.IsUpper(text[i + 1])))
                        newText.Append(' ');
                newText.Append(text[i]);
            }
            newText = newText.Replace("i OS", "iOS");
            return newText.ToString();
        }
    }
    public class PropMeta : Attribute, IPropMeta
    {
        [PropMeta(Preferencable = false)]
        public static int ActiveCount { get; set; }
        public static object _countlock = new object();
        public PropMeta() { lock (_countlock) { ActiveCount++; } }
        PropertyInfo Property;
        public static Func<List<PropMetaPreference>> Preferences;
        public static ConcurrentDictionary<PropertyInfo, PropMeta> MetaCache = new ConcurrentDictionary<PropertyInfo, PropMeta>();
        public static object _lock = new object();
        public static PropMeta Get(PropertyInfo prop, bool forceReload = false)
        {
            if(!forceReload)
            {
                if (MetaCache.ContainsKey(prop)) { return MetaCache[prop]; }
            }

            lock(_lock)
            {
                var attr = prop.GetCustomAttribute(typeof(PropMeta), false) as PropMeta;
                if (attr == null)
                {
                    if(MetaCache.ContainsKey(prop))
                    {
                        attr = MetaCache[prop];
                    }
                    else
                    {
                        attr = new PropMeta();
                    }
                }

                attr.Property = prop;
                MetaCache[prop] = attr;

                if (String.IsNullOrEmpty(attr.DisplayName))
                {
                    attr.DisplayName = prop.Name.AddSpaces();
                }

                if(attr.ColSpan == 0)
                {
                    attr.ColSpan = 4;
                    if (prop.PropertyType.Name == "Dimensions") { attr.ColSpan = 8; }
                    if (prop.IsHtml()) { attr.ColSpan = 12; }
                    if (prop.IsTextArea()) { attr.ColSpan = 12; }
                    if (prop.IsFileUpload()) { attr.ColSpan = 12; }
                }

                if (attr.Group == null) { attr.Group = "Misc."; }
       
                if (String.IsNullOrEmpty(attr.Icon))
                {
                    attr.Icon = "fad fa-cube";

                    if (prop.PropertyType.BaseType?.Name == "BaseEntity")
                    {
                        var typeMeta = TypeMeta.Get(prop.PropertyType);
                        attr.Icon = typeMeta.Icon;
                    }
                    else if (prop.Name == "Name" && prop.PropertyType == typeof(string)) { attr.Icon = "fad fa-tag"; }
                    else if (prop.IsTime()) { attr.Icon = "fad fa-clock"; }
                    else if (prop.IsTags()) { attr.Icon = "fad fa-tags"; }
                    else if (prop.IsIcon()) { attr.Icon = "fad fa-circle"; }
                    else if (prop.IsDate()) { attr.Icon = "fad fa-calendar-day"; }
                    else if (prop.IsDictionary()) { attr.Icon = "fad fa-book"; }
                    else if (prop.IsPercent()) { attr.Icon = "fad fa-percent"; }
                    else if (prop.IsCurrency()) { attr.Icon = "fad fa-coins"; }
                    else if (prop.IsImageUpload()) { attr.Icon = "fad fa-image"; }
                    else if (prop.IsFileUpload()) { attr.Icon = "fad fa-upload"; }
                    else if (prop.IsCreditCard()) { attr.Icon = "fad fa-credit-card"; }
                    else if (prop.IsEnum()) { attr.Icon = "fad fa-book"; }
                    else if (prop.IsDropDown()) { attr.Icon = "fad fa-list-alt"; }
                    else if (prop.IsTextArea()) { attr.Icon = "fad fa-text-height"; }
                    else if (prop.IsHtml()) { attr.Icon = "fad fa-code"; }
                    else if (prop.IsPassword()) { attr.Icon = "fad fa-key"; }
                    else if (prop.IsColor()) { attr.Icon = "fad fa-palette"; }

                    else if (prop.IsWebAddress()) { attr.Icon = "fad fa-globe"; }
                    else if (prop.IsEmail()) { attr.Icon = "fad fa-at"; }
                    else if (prop.IsPhoneNumber()) { attr.Icon = "fad fa-phone"; }

                    else if (prop.PropertyType.Name == "GeoLocation") { attr.Icon = "fad fa-map-marker-alt"; }
                    else if (prop.PropertyType.Name == "GeoLines") { attr.Icon = "fad fa-route"; }
                    else if (prop.PropertyType == typeof(string)) { attr.Icon = "fad fa-text"; }
                    else if (prop.PropertyType.Name == "Weight") { attr.Icon = "fad fa-weight"; }
                    else if (prop.PropertyType.Name == "Dimensions") { attr.Icon = "fad fa-ruler-triangle"; }
                    else if (prop.PropertyType.Name == "Length") { attr.Icon = "fad fa-ruler"; }
                    else if (prop.PropertyType == typeof(bool)) { attr.Icon = "fad fa-check-square"; }
                    else if (prop.PropertyType == typeof(int)) { attr.Icon = "fad fa-calculator"; }
                    else if (prop.PropertyType == typeof(double)) { attr.Icon = "fad fa-calculator"; }
                    else if (prop.PropertyType == typeof(decimal)) { attr.Icon = "fad fa-calculator"; }
                    else if (prop.PropertyType == typeof(long)) { attr.Icon = "fad fa-calculator"; }
                    else if (prop.PropertyType == typeof(float)) { attr.Icon = "fad fa-calculator"; }
                    else if (prop.PropertyType.Name == "DBUser") { attr.Icon = "fad fa-user"; }
                    else if (prop.PropertyType.BaseType?.Name == "BaseEntity") { attr.Icon = "fad fa-cube"; }
                    else if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?)) { attr.Icon = "fad fa-calendar"; }
                    else if (prop.PropertyType == typeof(TimeSpan) || prop.PropertyType == typeof(TimeSpan?)) { attr.Icon = "fad fa-stopwatch"; }
                }

                //attr.BindPreferences();

                return attr;
            }
        }

        public void BindPreferences()
        {
            if (Preferences == null) { return; }
            var props = this.GetType().GetProperties().ToList();
            foreach (var prop in props.Where(w => w.Name != "Preferences"))
            {
                var pref = Preferences().Where(w => w != null && w.Type == Property.ReflectedType.Name && w.Name == prop.Name && w.TypeProperty == Property.Name).FirstOrDefault();
                if (pref != null)
                {
                    var val = pref.GetValue(prop);
                    if (val != null)
                    {
                        prop.SetValue(this, val);
                    }
                }
            }
        }

        public class ConfigLevel : Attribute
        {
            public PreferenceLevel[] Levels { get; set; }
            public ConfigLevel(params PreferenceLevel[] levels)
            {
                Levels = levels;
            }
            public ConfigLevel(bool all)
            {
                if (all) { Levels = Enum.GetValues<PreferenceLevel>().Cast<PreferenceLevel>().ToArray(); }
                Levels = new PreferenceLevel[] { };
            }
        }


        [PropMeta(Group = "General", GroupIcon = "fad fa-box", Help = "The name of this field when displayed on a form, table or info screen.", Preferencable = false),Translate]
        public string DisplayName
        {
            get { return (string)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.DisplayName)), _DisplayName); }
            set { _DisplayName = value; }
        }
        string _DisplayName;




        [PropMeta(Group = "Forms", Preferencable = false, GroupIcon = "fad fa-box", Help = "The form group this field is rendered in when being created or edited."), Translate]
        public string Group
        {
            get { return (string)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.Group)), _Group); }
            set { _Group = value; }
        }
        string _Group;



        [PropMeta(Group = "Forms", Preferencable = false, GroupIcon = "fad fa-box", Help = "The display order of the form group this field belongs to.")]
        public int GroupIndex
        {
            get { return (int)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.GroupIndex)), _GroupIndex); }
            set { _GroupIndex = value; }
        }
        int _GroupIndex;

        [PropMeta(Preferencable = false)]
        public bool Private { get; set; }


        [PropMeta(Group = "Forms", GroupIcon = "fad fa-edit",Help = "The display order of this form field when shown on a create or edit form.", Preferencable = false)]
        public int Index
        {
            get { return (int)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.Index)), _Index); }
            set { _Index = value; }
        }
        int _Index;




        [PropMeta(Group = "Forms", Preferencable = false, GroupIcon = "fad fa-box", Help = "The icon of the form group this fields belongs to.")]
        public string GroupIcon
        {
            get { return (string)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.GroupIcon)), _GroupIcon); }
            set { _GroupIcon = value; }
        }
        string _GroupIcon;

        [PropMeta(Group = "Forms", Preferencable = false, GroupIcon = "fad fa-box", Help = "The icon of the form group this fields belongs to.")]
        public string GroupHelp
        {
            get { return (string)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.GroupHelp)), _GroupHelp); }
            set { _GroupHelp = value; }
        }
        string _GroupHelp;





        [PropMeta(Group = "General", Icon = "fad fa-circle", GroupIcon = "fad fa-box", Help = "The icon that best describes this fields content or purpose.", Preferencable = false),Icon]
        public string Icon
        {
            get { return (string)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.Icon)), _Icon); }
            set { _Icon = value; }
        }
        string _Icon;






        [PropMeta(Group = "General", Icon = "fad fa-question", GroupIcon = "fad fa-box", Help = "A helpful message to assist users in entering data into this field.", Preferencable = false), Translate]
        public string Help
        {
            get { return (string)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.Help)), _Help); }
            set { _Help = value; }
        }
        string _Help;







        [PropMeta(Group = "General", Icon = "fad fa-asterisk", GroupIcon = "fad fa-box", Help = "The default value entered into the field when its first initialized.", Preferencable = false)]
        public string DefaultValue
        {
            get { return (string)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.DefaultValue)), _DefaultValue); }
            set { _DefaultValue = value; }
        }
        string _DefaultValue;










        [PropMeta(Group = "Listing Views", Help = "When enabled this field field will show on table views.", Preferencable = false), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool ShowOnTable
        {
            get { return (bool)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.ShowOnTable)), _ShowOnTable); }
            set { _ShowOnTable = value; }
        }
        bool _ShowOnTable;










        [PropMeta(Group = "Listing Views", Help = "when enabled this field will show on listing views.", Preferencable = false), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool ShowOnList
        {
            get { return (bool)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.ShowOnList)), _ShowOnList); }
            set { _ShowOnList = value; }
        }
        bool _ShowOnList;










        [PropMeta(Group = "Listing Views", DisplayName = "Table Column Display Order", Help = "The order of which this field appears as a column when on a table.", Preferencable = false), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public int TableIndex
        {
            get { return (int)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.TableIndex)), _TableIndex); }
            set { _TableIndex = value; }
        }
        int _TableIndex;










        [PropMeta(Group = "Listing Views",  Help = "When enabled this field can be chosen as an optional column on tables views.", Preferencable = false), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool AllowOnTable
        {
            get { return (bool)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.AllowOnTable)), _AllowOnTable); }
            set { _AllowOnTable = value; }
        }
        bool _AllowOnTable;











        [PropMeta(Group = "Features", Icon = "fad fa-filter", DisplayName = "Filter", Help = "When enabled this field can be used to filter listing views."), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool AllowFiltering
        {
            get { return (bool)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.AllowFiltering)), _AllowFiltering); }
            set { _AllowFiltering = value; }
        }
        bool _AllowFiltering = true;

        [PropMeta(Group = "Features", Icon = "fad fa-filter", DisplayName = "Filter", Help = "When enabled this field can be used to filter listing views."), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool AllowSorting
        {
            get { return (bool)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.AllowSorting)), _AllowSorting); }
            set { _AllowSorting = value; }
        }
        bool _AllowSorting = false;



        [PropMeta(Group = "Features", Icon = "fad fa-download", DisplayName = "Filter", Help = "When enabled this field can be added to data exports."), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool AllowExport
        {
            get { return (bool)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.AllowExport)), _AllowExport); }
            set { _AllowExport = value; }
        }
        bool _AllowExport = true;



        [PropMeta(Group = "Features", Icon = "fad fa-upload", DisplayName = "Filter", Help = "When enabled this field can be targeted when importing data."), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool AllowImport
        {
            get { return (bool)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.AllowImport)), _AllowImport); }
            set { _AllowImport = value; }
        }
        bool _AllowImport = true;











        [PropMeta(Group = "Forms", Help = "When enabled this field will show on create forms.",Preferencable = false), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool ShowOnCreate
        {
            get { return (bool)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.ShowOnCreate)), _ShowOnCreate); }
            set { _ShowOnCreate = value; }
        }
        bool _ShowOnCreate;











        [PropMeta(Group = "Forms", Help = "When enabled this field will show on edit forms.", Preferencable = false), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool ShowOnEdit
        {
            get { return (bool)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.ShowOnEdit)), _ShowOnEdit); }
            set { _ShowOnEdit = value; }
        }
        bool _ShowOnEdit;











        [PropMeta(Group = "Features",Icon = "fad fa-info-square", Help = "When enabled this field will show on info tabs."), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool ShowOnInfo
        {
            get { return (bool)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.ShowOnInfo)), _ShowOnInfo); }
            set { _ShowOnInfo = value; }
        }
        bool _ShowOnInfo;











        [PropMeta(Group = "Forms", DisplayName = "Form Column Span", Help = "Dictates the total column span when field is shown in standard 12 column form.", Preferencable = false)]
        public int ColSpan
        {
            get { return (int)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.ColSpan)), _ColSpan); }
            set { _ColSpan = value; }
        }
        int _ColSpan;











        [PropMeta(Group = "Forms", DisplayName = "Modal Form Column Span", Help = "Dictates the total column span when field is shown in a popup 12 column form.", Preferencable = false)]
        public int ModalColSpan
        {
            get { return (int)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.ModalColSpan)), _ModalColSpan); }
            set { _ModalColSpan = value; }
        }
        int _ModalColSpan = 12;













        [PropMeta(Group = "Uploads"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public long MaximumFileSizeKB
        {
            get { return (long)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.MaximumFileSizeKB)), _MaximumFileSizeKB); }
            set { _MaximumFileSizeKB = value; }
        }
        long _MaximumFileSizeKB;











        [PropMeta(Group = "Uploads"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public string AllowedExtensions
        {
            get { return (string)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.AllowedExtensions)), _AllowedExtensions); }
            set { _AllowedExtensions = value; }
        }
        string _AllowedExtensions;











        [PropMeta(Group = "Uploads"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public string MaximumWidth
        {
            get { return (string)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.MaximumWidth)), _MaximumWidth); }
            set { _MaximumWidth = value; }
        }
        string _MaximumWidth;











        [PropMeta(Group = "Uploads"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public string MaximumHeight
        {
            get { return (string)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.MaximumHeight)), _MaximumHeight); }
            set { _MaximumHeight = value; }
        }
        string _MaximumHeight;








        public bool Preferencable = true;





        [PropMeta(Group = "Features", Icon = "fad fa-search", Help = "When enabled this field can be searched using global search."), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool GlobalSearch
        {
            get { return (bool)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.GlobalSearch)), _GlobalSearch); }
            set { _GlobalSearch = value; }
        }
        bool _GlobalSearch;


        [PropMeta(Group = "Features", Icon = "fad fa-search", Help = "When enabled this field can be searched using listing/table view search."), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool ListingSearch
        {
            get { return (bool)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.ListingSearch)), _ListingSearch); }
            set { _ListingSearch = value; }
        }
        bool _ListingSearch = true;



        [PropMeta(Group = "Features", Preferencable = false, Help = "When enabled this field will display in its own form tab."), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool ShowAsEditorTab
        {
            get { return (bool)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.ShowAsEditorTab)), _ShowAsEditorTab); }
            set { _ShowAsEditorTab = value; }
        }
        bool _ShowAsEditorTab = true;









        [PropMeta(Group = "Features", Preferencable = false, Help = "When enabled this field will display in its own form section."), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool DisplayAsFormSection
        {
            get { return (bool)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.DisplayAsFormSection)), _DisplayAsFormSection); }
            set { _DisplayAsFormSection = value; }
        }
        bool _DisplayAsFormSection;





        [PropMeta(Group = "Features", Icon = "fad fa-taciometer", Help = "When enabled this field will show up on dashboards."), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool ShowOnDashboard
        {
            get { return (bool)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.ShowOnDashboard)), _ShowOnDashboard); }
            set { _ShowOnDashboard = value; }
        }
        bool _ShowOnDashboard;











        [PropMeta(Group = "Collection Features", Preferencable = false)]
        public string NavTableFields
        {
            get { return (string)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.NavTableFields)), _NavTableFields); }
            set { _NavTableFields = value; }
        }
        string _NavTableFields;











        [PropMeta(Group = "Collection Features", DisplayName = "Listing Tab", Help = "When enabled this collection will show as a listing on on this entities details screen."), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool NavTab
        {
            get { return (bool)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.NavTab)), _NavTab); }
            set { _NavTab = value; }
        }
        bool _NavTab = true;











        [PropMeta(Group = "Collection Features", DisplayName = "Row Counter", Help = "When enabled this will show a row counter on listing tabs containing this collection"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool ListingCounter
        {
            get { return (bool)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.DefaultValue)), _ListingCounter); }
            set { _ListingCounter = value; }
        }
        bool _ListingCounter;











        [PropMeta(Group = "Collection Features", Help = "When enabled this allows creation on listing tabs containing this collection."), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool CanAddNav
        {
            get { return (bool)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.CanAddNav)), _CanAddNav); }
            set { _CanAddNav = value; }
        }
        bool _CanAddNav = true;











        [PropMeta(Group = "Collection Features"), BoolStyle(BoolStyle.Styles.EnabledDisabled)]
        public bool CanDeleteNav
        {
            get { return (bool)PropertyPreferenceItem.GetPreference(Property, typeof(PropMeta).GetProperty(nameof(PropMeta.CanDeleteNav)), _CanDeleteNav); }
            set { _CanDeleteNav = value; }
        }
        bool _CanDeleteNav = true;











    }

    public class CoreAttribute : Attribute
    {

    }

    public class Indexable : Attribute { }

    public class RequiredNonDB : Attribute { }


    public interface IListSource
    {
        List<ListItem> Items(object session, object context);
    }

    public class ListSource : CoreAttribute
    {
        public Type Type { get; set; }
        public List<ListItem> GetItems(object session, object context)
        {
            var i = Activator.CreateInstance(Type) as IListSource;
            return i.Items(session, context);
        }
        public ListSource(Type type)
        {
            Type = type;
        }

        public ListSource()
        {
        }
    }

    public class Dropdown : CoreAttribute
    { }

        public class MultiSelectSource : CoreAttribute
    {
        public Type Type { get; set; }
        public List<ListItem> GetItems(object session, object context)
        {
            var i = Activator.CreateInstance(Type) as IListSource;
            return i.Items(session, context);
        }
        public MultiSelectSource(Type type)
        {
            Type = type;
        }
        public MultiSelectSource()
        {
        }
    }

    public class MultiSelect : CoreAttribute
    {

    }

    public class Color : CoreAttribute
    {
        public bool Basic { get; set; }
    }

    public class Icon : CoreAttribute
    {
        public bool Basic { get; set; }
    }
    public class Tags : CoreAttribute 
    { 
        public Type ListSourceType { get; set; }
        public bool FreeTyping { get; set; }
    }
    public class Date : CoreAttribute 
    {
        public int HostoricRangeDays { get; set; }
        public int FutureRangeDays { get; set; }
    }
    public class Time : CoreAttribute 
    {
        public Styles Style { get; set; }
        public enum Styles
        {
            AMPM,
            H24,
            Clock
        }
    }
    public class Code : CoreAttribute { }
    public class Percent : CoreAttribute { }

    public class CoreDictionary : Attribute
    {
        public CoreDictionary(string key, Types types = Types.Standard)
        {
            Key = key;
            Type = types;
        }
        public string Key { get; set; }
        public Types Type { get; set; }

        public enum Types
        {
            Standard,
            MultiLevel
        }
    }

    public class AccountingAccount : CoreAttribute
    {

    }

    public class AccountingTaxRate : CoreAttribute
    {

    }

    public class AccountingUser : CoreAttribute
    {

    }

    public class ImageUpload : FileUpload
    {
        public int MaxWidth { get; set; } = -1;
        public int MaxHeight { get; set; } = -1;
        public string AspectRatio { get; set; }
    }
    public class FileUpload : CoreAttribute 
    {
        public string Path { get; set; } = "/Content/[TYPE]/[PROPERTY]/[GUID].[EXT]";
        public string Accept { get; set; }
        public int MaxKb { get; set; } = 1024;

    }
    public class ReadOnly : CoreAttribute { }
    public class ConditionalReadOnly : CoreAttribute
    {
        public Type Type { get; set; }
        public ConditionalReadOnly(Type type)
        {
            Type = type;
        }
    }
    public interface IConditionalReadOnly
    {
        bool IsReadOnly(object session, object context);
    }

    public class ConditionalHide : CoreAttribute
    {
        public Type Type { get; set; }
        public ConditionalHide(Type type)
        {
            Type = type;
        }
    }
    public interface IConditionalHide
    {
        bool IsHidden(object session, object context);
    }

    public class BoolStyle : CoreAttribute
    { 
        public BoolStyle(Styles style, string TRUE = null, string FALSE = null)
        {
            Style = style;
            if(TRUE == null || FALSE == null)
            {
                switch (style)
                {
                    case Styles.OnOff:
                        True = "On";
                        False = "Off";
                        break;
                    case Styles.YesNo:
                        True = "Yes";
                        False = "No";
                        break;
                    case Styles.OnlineOffline:
                        True = "Online";
                        False = "Offline";
                        break;
                    case Styles.AcceptReject:
                        True = "Accept";
                        False = "Decline";
                        break;
                    case Styles.GrantDeny:
                        True = "Grant";
                        False = "Deny";
                        break;
                    case Styles.ActiveInactive:
                        True = "Active";
                        False = "Inactive";
                        break;
                    case Styles.TrueFalse:
                        True = "True";
                        False = "False";
                        break;
                    case Styles.AvailableUnavailable:
                        True = "Available";
                        False = "Unavailable";
                        break;
                    case Styles.HiddenVisible:
                        True = "Visible";
                        False = "Hidden";
                        break;
                    case Styles.ConfirmedDeclined:
                        True = "Confirmed";
                        False = "Declined";
                        break;
                    case Styles.VerfiedUnverified:
                        True = "Verfied";
                        False = "Unverified";
                        break;
                    case Styles.ApprovedDeclined:
                        True = "Approved";
                        False = "Declined";
                        break;
                    case Styles.AuthorisedRejected:
                        True = "Authorised";
                        False = "Rejected";
                        break;
                    case Styles.OpenClosed:
                        True = "Open";
                        False = "Closed";
                        break;
                    case Styles.EnabledDisabled:
                        True = "Enabled";
                        False = "Disabled";
                        break;
                    case Styles.PublicPrivate:
                        True = "Public";
                        False = "Private";
                        break;
                }
            }
            else
            {
                True = TRUE;
                False = FALSE;
            }
        }
        public Styles Style { get; set; }
        public string True { get; set; } = "TRUE";
        public string False { get; set; } = "FALSE";
        public enum Styles
        {
            YesNo,
            Custom,
            Toggle,
            OnOff,
            OnlineOffline,
            AcceptReject,
            GrantDeny,
            ActiveInactive,
            TrueFalse,
            AvailableUnavailable,
            HiddenVisible,
            ConfirmedDeclined,
            VerfiedUnverified,
            ApprovedDeclined,
            AuthorisedRejected,
            OpenClosed,
            EnabledDisabled,
            PublicPrivate
        }
    }

    public static class PropertyHelpers
    {
        public static BoolStyle BoolStyle(this PropertyInfo prop)
        {
            return (BoolStyle)(prop.GetCustomAttribute(typeof(BoolStyle)) ?? new BoolStyle(MoltenCore.Attributes.BoolStyle.Styles.YesNo));
        }

        public static bool IsTags(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(Tags)) != null) { return true; }
            return false;
        }

        public static bool IsFileUpload(this PropertyInfo prop)
        {
            return prop.PropertyType.Name.Contains("Upload");
        }

        public static bool IsImageUpload(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(ImageUpload)) != null) { return true; }
            return false;
        }

        public static bool IsIndexable(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(Indexable)) != null) { return true; }
            return false;
        }

        public static bool IsColor(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(Color)) != null) { return true; }
            return false;
        }

        public static bool IsHtml(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.Html) { return true; }
            }
            return false;
        }

        public static bool IsDropDown(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(ListSource)) != null) { return true; }
            if (prop.GetCustomAttribute(typeof(Dropdown)) != null) { return true; }
            if (prop.GetCustomAttribute(typeof(AccountingAccount)) != null) { return true; }
            if (prop.GetCustomAttribute(typeof(AccountingTaxRate)) != null) { return true; }
            if (prop.GetCustomAttribute(typeof(AccountingUser)) != null) { return true; }
            return false;
        }

        public static bool IsMultiSelect(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(MultiSelectSource)) != null) { return true; }
            if (prop.GetCustomAttribute(typeof(MultiSelect)) != null) { return true; }
            return false;
        }

        public static bool IsDictionary(this PropertyInfo prop)
        {
            if(prop.PropertyType.Name == "DictionaryItem"){ return true; }
            return prop.GetCustomAttribute(typeof(CoreDictionary)) != null;
        }

        public static bool IsBaseEntity(this PropertyInfo prop)
        {
            if (prop.PropertyType.BaseType != null && prop.PropertyType.BaseType.Name == "BaseEntity") { return true; }
            return false;
        }

        public static bool IsBaseEntity(this Type prop)
        {
            if (prop.BaseType != null && prop.BaseType.Name == "BaseEntity") { return true; }
            return false;
        }

        public static string DictionaryKey(this PropertyInfo prop)
        {
            return ((CoreDictionary)prop.GetCustomAttribute(typeof(CoreDictionary)))?.Key;
        }

        public static bool IsEnum(this PropertyInfo prop)
        {
            return prop.PropertyType.IsEnum || (Nullable.GetUnderlyingType(prop.PropertyType)?.IsEnum ?? false);
        }

        public static bool IsEnum(this Type prop)
        {
            if (prop == null) { return false; }
            return prop.IsEnum || (Nullable.GetUnderlyingType(prop)?.IsEnum ?? false);
        }

        public static bool IsPercent(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(Percent)) != null)
            {
                return true;
            }
            return false;
        }

        public static string DisplayName(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DisplayAttribute)) != null)
            {
                var ds = prop.GetCustomAttribute(typeof(DisplayAttribute)) as DisplayAttribute;
                return ds.Name;
            }
            return prop.Name;
        }

        public static bool IsRequired(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(RequiredAttribute)) != null)
            {
                return true;
            }
            return false;
        }

        public static bool IsIcon(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(Icon)) != null)
            {
                return true;
            }
            return false;
        }


        public static bool Isbool(this PropertyInfo prop)
        {
            return prop.PropertyType == typeof(bool) || prop.PropertyType == typeof(bool?);
        }

        public static bool IsNumber(this PropertyInfo prop)
        {
            var nums = new Type[] { typeof(int), typeof(long), typeof(decimal), typeof(float) };
            if (nums.Contains(prop.PropertyType)) { return true; }
            if (nums.Contains(Nullable.GetUnderlyingType(prop.PropertyType))) { return true; }

            return false;
        }

        public static bool IsNumber(this Type prop)
        {
            var nums = new Type[] { typeof(int), typeof(long), typeof(decimal), typeof(float) };
            if (nums.Contains(prop)) { return true; }
            if (nums.Contains(Nullable.GetUnderlyingType(prop))) { return true; }

            return false;
        }


        public static Type GetEnumType(this PropertyInfo prop)
        {
            if(prop.PropertyType.IsEnum)
            {
                return prop.PropertyType;
            }
            if(Nullable.GetUnderlyingType(prop.PropertyType).IsEnum)
            {
                return Nullable.GetUnderlyingType(prop.PropertyType);
            }
            return null;
        }


        public static int MaxLength(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(MaxLengthAttribute)) != null)
            {
                var ds = prop.GetCustomAttribute(typeof(MaxLengthAttribute)) as MaxLengthAttribute;
                return ds.Length;
            }
            return -1;
        }

        public static int MinLength(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(MinLengthAttribute)) != null)
            {
                var ds = prop.GetCustomAttribute(typeof(MinLengthAttribute)) as MinLengthAttribute;
                return ds.Length;
            }
            return -1;
        }

        public static RangeAttribute Range(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(RangeAttribute)) != null)
            {
                var ds = prop.GetCustomAttribute(typeof(RangeAttribute)) as RangeAttribute;
                return ds;
            }
            return null;
        }

        public static bool IsCurrency(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.Currency)
                {
                    if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool IsCreditCard(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.CreditCard)
                {
                    if (prop.PropertyType == typeof(string))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool IsURL(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.Url)
                {
                    if (prop.PropertyType == typeof(string))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool IsPostalCode(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.PostalCode) { return true; }
            }
            return false;
        }

        public static bool IsPassword(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.Password) { return true; }
            }
            return false;
        }

        public static bool IsEmail(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.EmailAddress) { return true; }
            }
            return false;
        }

        public static bool IsPhoneNumber(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.PhoneNumber) { return true; }
            }
            return false;
        }

        public static bool IsWebAddress(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.Url) { return true; }
            }
            return false;
        }

        public static bool IsTextArea(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.MultilineText) { return true; }
            }
            return false;
        }

        public static bool IsTime(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.Time) { return true; }
            }
            return false;
        }

        public static bool IsDate(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.Date) { return true; }
            }

            return false;
        }


        public static bool IsWeight(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(WeightMeasurement)) != null)
            {
                return true;
            }
            return false;
        }

        public static bool IsSizeMeasurement(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(SizeMeasurement)) != null)
            {
                return true;
            }
            return false;
        }

        public static string EnumIcon(this object enumVal)
        {
            try
            {
                var enumType = enumVal.GetType();
                var memberInfos = enumType.GetMember(enumVal.ToString());
                var enumValueMemberInfo = memberInfos.FirstOrDefault(m => m.DeclaringType == enumType);
                var valueAttributes = enumValueMemberInfo.GetCustomAttributes(typeof(PropMeta), false);
                if (valueAttributes.Any())
                {
                    var meta = ((PropMeta)valueAttributes[0]);
                    return meta.Icon;
                }

                valueAttributes = enumValueMemberInfo.GetCustomAttributes(typeof(ConstantsIcon), false);
                if (valueAttributes.Any())
                {
                    var meta = ((ConstantsIcon)valueAttributes[0]);
                    return meta.Icon;
                }
            }
            catch(Exception e) {
            
            }
            return null;
        }

        public static string EnumDisplayName(this object enumVal)
        {
            return enumVal.ToString().AddSpaces();
        }

  
    }
}
