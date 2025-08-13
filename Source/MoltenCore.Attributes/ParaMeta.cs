using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text;

namespace MoltenCore.Attributes
{
    public class ParaMeta : Attribute
    {
        public static ConcurrentDictionary<ParameterInfo, ParaMeta> MetaCache = new ConcurrentDictionary<ParameterInfo, ParaMeta>();

        public string DisplayName { get; set; }
        public string Icon { get; set; }
        public string Help { get; set; }
        public bool IsRequired { get; set; }
        public DataType DataType { get; set; }
        public ParameterInfo Parameter { get;  set; }

        public static object _lock = new object();

        public static ParaMeta Get(ParameterInfo param, bool forceReload = false)
        {
            if (!forceReload)
            {
                if (MetaCache.ContainsKey(param)) { return MetaCache[param]; }  
            }

            lock (_lock)
            {
                var attr = param.GetCustomAttribute(typeof(ParaMeta), false) as ParaMeta;
                if (attr == null)
                {
                    if (MetaCache.ContainsKey(param))
                    {
                        attr = MetaCache[param];
                    }
                    else
                    {
                        attr = new ParaMeta();
                    }
                }
                 
                attr.Parameter = param;
                MetaCache[param] = attr;

                if (String.IsNullOrEmpty(attr.DisplayName))
                {
                    attr.DisplayName = param.Name.AddSpaces();
                }

                if (String.IsNullOrEmpty(attr.Icon))
                {
                    attr.Icon = "fad fa-cube";

                    if (param.ParameterType.BaseType?.Name == "BaseEntity")
                    {
                        var typeMeta = TypeMeta.Get(param.ParameterType);
                        attr.Icon = typeMeta.Icon;
                    }
                    else if (param.Name == "Name" && param.ParameterType == typeof(string)) { attr.Icon = "fad fa-tag"; }
                    else if (param.IsTime()) { attr.Icon = "fad fa-clock"; }
                    else if (param.IsTags()) { attr.Icon = "fad fa-tags"; }
                    else if (param.IsIcon()) { attr.Icon = "fad fa-circle"; }
                    else if (param.IsDate()) { attr.Icon = "fad fa-calendar-day"; }
                    else if (param.IsDictionary()) { attr.Icon = "fad fa-book"; }
                    else if (param.IsPercent()) { attr.Icon = "fad fa-percent"; }
                    else if (param.IsCurrency()) { attr.Icon = "fad fa-coins"; }
                    else if (param.IsImageUpload()) { attr.Icon = "fad fa-image"; }
                    else if (param.IsFileUpload()) { attr.Icon = "fad fa-upload"; }
                    else if (param.IsCreditCard()) { attr.Icon = "fad fa-credit-card"; }
                    else if (param.IsEnum()) { attr.Icon = "fad fa-book"; }
                    else if (param.IsDropDown()) { attr.Icon = "fad fa-list-alt"; }
                    else if (param.IsTextArea()) { attr.Icon = "fad fa-text-height"; }
                    else if (param.IsHtml()) { attr.Icon = "fad fa-code"; }
                    else if (param.IsPassword()) { attr.Icon = "fad fa-key"; }
                    else if (param.IsColor()) { attr.Icon = "fad fa-palette"; }

                    else if (param.IsWebAddress()) { attr.Icon = "fad fa-globe"; }
                    else if (param.IsEmail()) { attr.Icon = "fad fa-at"; }
                    else if (param.IsPhoneNumber()) { attr.Icon = "fad fa-phone"; }

                    else if (param.ParameterType.Name == "GeoLocation") { attr.Icon = "fad fa-map-marker-alt"; }
                    else if (param.ParameterType == typeof(string)) { attr.Icon = "fad fa-text"; }
                    else if (param.ParameterType == typeof(bool)) { attr.Icon = "fad fa-check-square"; }
                    else if (param.ParameterType == typeof(int)) { attr.Icon = "fad fa-calculator"; }
                    else if (param.ParameterType == typeof(double)) { attr.Icon = "fad fa-calculator"; }
                    else if (param.ParameterType == typeof(decimal)) { attr.Icon = "fad fa-calculator"; }
                    else if (param.ParameterType == typeof(long)) { attr.Icon = "fad fa-calculator"; }
                    else if (param.ParameterType == typeof(float)) { attr.Icon = "fad fa-calculator"; }
                    else if (param.ParameterType.Name == "DBUser") { attr.Icon = "fad fa-user"; }
                    else if (param.ParameterType.BaseType?.Name == "BaseEntity") { attr.Icon = "fad fa-cube"; }
                    else if (param.ParameterType == typeof(DateTime) || param.ParameterType == typeof(DateTime?)) { attr.Icon = "fad fa-calendar"; }
                    else if (param.ParameterType == typeof(TimeSpan) || param.ParameterType == typeof(TimeSpan?)) { attr.Icon = "fad fa-stopwatch"; }
                }

                return attr;

            }
        }
    }

    public static class ParaMetaMetaExtensions
    {
        public static ParaMeta Meta(this ParameterInfo param, bool forceReload = false)
        {
            return ParaMeta.Get(param, forceReload);
        }
    }

    public static class ParameterHelpers
    {
        public static BoolStyle BoolStyle(this ParameterInfo prop)
        {
            return (BoolStyle)(prop.GetCustomAttribute(typeof(BoolStyle)) ?? new BoolStyle(MoltenCore.Attributes.BoolStyle.Styles.Toggle));
        }

        public static bool IsTags(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(Tags)) != null) { return true; }
            return false;
        }

        public static bool IsFileUpload(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(FileUpload)) != null) { return true; }
            return false;
        }

        public static bool IsImageUpload(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(ImageUpload)) != null) { return true; }
            return false;
        }

        public static bool IsIndexable(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(Indexable)) != null) { return true; }
            return false;
        }

        public static bool IsColor(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(Color)) != null) { return true; }
            return false;
        }

        public static bool IsHtml(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.Html) { return true; }
            }
            return false;
        }

        public static bool IsDropDown(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(ListSource)) != null) { return true; }
            return false;
        }

        public static bool IsDictionary(this ParameterInfo prop)
        {
            return prop.GetCustomAttribute(typeof(CoreDictionary)) != null;
        }



        public static string DictionaryKey(this ParameterInfo prop)
        {
            return ((CoreDictionary)prop.GetCustomAttribute(typeof(CoreDictionary)))?.Key;
        }

        public static bool IsEnum(this ParameterInfo prop)
        {
            return prop.ParameterType.IsEnum;
        }

        public static bool IsPercent(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(Percent)) != null)
            {
                return true;
            }
            return false;
        }

        public static bool IsMultiSelect(this ParameterInfo prop)
        {

            return false;
        }

        public static string DisplayName(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DisplayAttribute)) != null)
            {
                var ds = prop.GetCustomAttribute(typeof(DisplayAttribute)) as DisplayAttribute;
                return ds.Name;
            }
            return prop.Name;
        }

        public static bool IsRequired(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(RequiredAttribute)) != null)
            {
                return true;
            }
            return false;
        }

        public static bool IsIcon(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(Icon)) != null)
            {
                return true;
            }
            return false;
        }


        public static bool Isbool(this ParameterInfo prop)
        {
            return prop.ParameterType == typeof(bool);
        }


        public static int MaxLength(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(MaxLengthAttribute)) != null)
            {
                var ds = prop.GetCustomAttribute(typeof(MaxLengthAttribute)) as MaxLengthAttribute;
                return ds.Length;
            }
            return -1;
        }

        public static int MinLength(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(MinLengthAttribute)) != null)
            {
                var ds = prop.GetCustomAttribute(typeof(MinLengthAttribute)) as MinLengthAttribute;
                return ds.Length;
            }
            return -1;
        }

        public static RangeAttribute Range(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(RangeAttribute)) != null)
            {
                var ds = prop.GetCustomAttribute(typeof(RangeAttribute)) as RangeAttribute;
                return ds;
            }
            return null;
        }

        public static bool IsCurrency(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.Currency)
                {
                    if (prop.ParameterType == typeof(decimal) || prop.ParameterType == typeof(decimal?))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool IsCreditCard(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.CreditCard)
                {
                    if (prop.ParameterType == typeof(string))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool IsPostalCode(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.PostalCode) { return true; }
            }
            return false;
        }

        public static bool IsPassword(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.Password) { return true; }
            }
            return false;
        }

        public static bool IsEmail(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.EmailAddress) { return true; }
            }
            return false;
        }

        public static bool IsPhoneNumber(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.PhoneNumber) { return true; }
            }
            return false;
        }

        public static bool IsWebAddress(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.Url) { return true; }
            }
            return false;
        }

        public static bool IsTextArea(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.MultilineText) { return true; }
            }
            return false;
        }

        public static bool IsTime(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.Time) { return true; }
            }
            return false;
        }

        public static bool IsDate(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(DataTypeAttribute)) != null)
            {
                var dt = prop.GetCustomAttribute(typeof(DataTypeAttribute)) as DataTypeAttribute;
                if (dt.DataType == DataType.Date) { return true; }
            }

            return false;
        }

        public static bool IsWeight(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(WeightMeasurement)) != null)
            {
                return true;
            }
            return false;
        }

        public static bool IsSizeMeasurement(this ParameterInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(SizeMeasurement)) != null)
            {
                return true;
            }
            return false;
        }
    }
}
