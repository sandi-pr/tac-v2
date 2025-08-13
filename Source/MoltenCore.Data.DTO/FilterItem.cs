using MoltenCore.Constants.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace MoltenCore.Data.DTO
{
    public class FilterItem
    {
        public FilterItem(string modelType) { ModelType = modelType; }
        public string PropertyName { get; set; }
        public string ModelType  { get; set;}
        public string DisplayNane { get; set; }
        public string Icon { get; set; }
        public List<Option> CurrentSelections { get; set; } = new List<Option>();
        public string Descriptor
        {
            get {
                if (IsSpecificUser)
                {
                    return UserFilter.ToString();
                }
                if (IsSpecificUserDepartment)
                {
                    return "In Department " + UserFilter.ToString();
                }
                if (IsSpecificUserGroup)
                {

                }
                if (Type == FilterType.Enum)
                {
                    return string.Join(", ", CurrentSelections.Select(s => s.Value));
                }
                if (Type == FilterType.Assignee)
                {
                    return "Assigned To " + UserFilter.ToString();
                }
                if (IsSpecificUserManager)
                {
                    return "Manager Is " + UserFilter.ToString();
                }
                if (IsSpecificUserOrganisation)
                {
                    return "Organisation is " + UserFilter.ToString();
                }
                if (IsSpecificOrganisation)
                {
                    return "Organisation is " + OrganisationFilter?.ToString();
                }
                if (After != null && Before != null) { return "Between " + After.Value.ToString("dd/MM/yyyy") + " and "+ Before.Value.ToString("dd/MM/yyyy"); ; }
                if (Date != null) { return "On " +Date.Value.ToString("dd/MM/yyyy"); }
                if (After != null) { return "After " + After.Value.ToString("dd/MM/yyyy"); }
                if (Before != null) { return "Before " + Before.Value.ToString("dd/MM/yyyy"); }

                var nType = GetFilterNumberType();
                if (nType != null)
                {
                    if (IsMoreThan)
                    {
                        var morethan = GetFilterNumberValue(NumberValueType.Morethan);
                        if (morethan == null) { return null; }
                        return "More Than " + morethan;
                    }
                    if (IsLessThan)
                    {
                        var lessthan = GetFilterNumberValue(NumberValueType.LessThen);
                        if (lessthan == null) { return null; }
                        return "Less Than " + lessthan;
                    }
                    if (IsEqualTo)
                    {
                        var equalto = GetFilterNumberValue(NumberValueType.EqualTo);
                        if (equalto == null) { return null; }
                        return "" + equalto;
                    }
                    if (IsBetween)
                    {
                        var morethan = GetFilterNumberValue(NumberValueType.Morethan);
                        if (morethan == null) { return null; }
                        var lessthan = GetFilterNumberValue(NumberValueType.LessThen);
                        if (lessthan == null) { return null; }
                        return "Between " + morethan + " and " + lessthan;
                    }
                }
                return String.Join(", ",CurrentSelections.Select(s => s.Key));
            }
        }
        public bool Enabled
        {
            get 
            {
                return CurrentSelections.Any(); 
            
            }
        }

        public object GetFilterNumberValue(NumberValueType type)
        {
            PropertyInfo prop = null;
            switch (type)
            {
                case NumberValueType.EqualTo:
                    prop = this.GetType().GetProperty("EqualTo" + this.Type.ToString());
                    break;
                case NumberValueType.LessThen:
                    prop = this.GetType().GetProperty("LessThan" + this.Type.ToString());
                    break;
                case NumberValueType.Morethan:
                    prop = this.GetType().GetProperty("MoreThan" + this.Type.ToString());
                    break;
            }
            return prop.GetValue(this);
        }

        public void SetFilterNumberValue(object value, NumberValueType type)
        {
            PropertyInfo prop = null;
            switch (type)
            {
                case NumberValueType.EqualTo:
                    prop = this.GetType().GetProperty("EqualTo" + this.Type.ToString());
                    break;
                case NumberValueType.LessThen:
                    prop = this.GetType().GetProperty("LessThan" + this.Type.ToString());
                    break;
                case NumberValueType.Morethan:
                    prop = this.GetType().GetProperty("MoreThan" + this.Type.ToString());
                    break;
            }
            prop.SetValue(this, value);
        }

        public Type GetFilterNumberType()
        {
            switch (this.Type)
            {
                case FilterType.Long:
                    return typeof(long?);
                case FilterType.Double:
                    return typeof(double?);
                case FilterType.Float:
                    return typeof(float?);
                case FilterType.Currency:
                    return typeof(decimal?);
                case FilterType.Decimal:
                    return typeof(decimal?);
                case FilterType.Int:
                    return typeof(int?);
            }
            return null;
        }

        public bool SingleSelection
        {
            get
            {
                if (Type == FilterType.Bool) { return true; }
                if (Type == FilterType.Date) { return true; }
                if (Type == FilterType.Int) { return true; }
                if (Type == FilterType.Double) { return true; }
                if (Type == FilterType.User) { return true; }
                if (Type == FilterType.Entity) { return true; }
                if (Type == FilterType.Float) { return true; }
                if (Type == FilterType.Long) { return true; }
                if (Type == FilterType.Decimal) { return true; }
                if (Type == FilterType.Currency) { return true; }
                if (Type == FilterType.Organisation) { return true; }
                if (Type == FilterType.Enum) { return true; }
                return false;
            }
        }

        public bool RequiresInputFields
        {
            get
            {
                if (Type == FilterType.Date) { return true; }
                if (Type == FilterType.Assignee) { return true; }
                if (Type == FilterType.Int) { return true; }
                if (Type == FilterType.Double) { return true; }
                if (Type == FilterType.User) { return true; }
                if (Type == FilterType.Entity) { return true; }
                if (Type == FilterType.Float) { return true; }
                if (Type == FilterType.Long) { return true; }
                if (Type == FilterType.Decimal) { return true; }
                if (Type == FilterType.Currency) { return true; }
                if (Type == FilterType.Organisation) { return true; }
                if (Type == FilterType.Enum) { return true; }
                return false;
            }
        }

        public bool IsSpecificDate
        {
            get
            {
                return Type == FilterType.Date && CurrentSelections.Where(w => w.Value.ToString() == "Day").Any();
            }
        }

        public bool IsDuringDate
        {
            get
            {
                return Type == FilterType.Date && CurrentSelections.Where(w => w.Value.ToString() == "Between").Any();
            }
        }

        public bool IsAfterDate
        {
            get
            {
                return Type == FilterType.Date && CurrentSelections.Where(w => w.Value.ToString() == "After").Any();
            }
        }

        public bool IsBeforeDate
        {
            get
            {
                return Type == FilterType.Date && CurrentSelections.Where(w => w.Value.ToString() == "Before").Any();
            }
        }

        public bool IsMoreThan
        {
            get
            {
                return IsNumberFilter && CurrentSelections.Where(w => w.Value.ToString() == "More").Any();
            }
        }

        public bool IsLessThan
        {
            get
            {
                return IsNumberFilter && CurrentSelections.Where(w => w.Value.ToString() == "Less").Any();
            }
        }

        public bool IsEqualTo
        {
            get
            {
                return IsNumberFilter && CurrentSelections.Where(w => w.Value.ToString() == "Equal").Any();
            }
        }

        public bool IsBetween
        {
            get
            {
                return IsNumberFilter && CurrentSelections.Where(w => w.Value.ToString() == "Between").Any();
            }
        }

        public bool IsSpecificUser
        {
            get
            {
                return Type == FilterType.User && CurrentSelections.Where(w => w.Value.ToString() == "User").Any();
            }
        }

        public bool IsSpecificUserGroup
        {
            get
            {
                return Type == FilterType.User && CurrentSelections.Where(w => w.Value.ToString() == "Group").Any();
            }
        }

        public bool IsSpecificUserOrganisation
        {
            get
            {
                return Type == FilterType.User && CurrentSelections.Where(w => w.Value.ToString() == "Organisation").Any();
            }
        }

        public bool IsSpecificUserDepartment
        {
            get
            {
                return Type == FilterType.User && CurrentSelections.Where(w => w.Value.ToString() == "Department").Any();
            }
        }

        public bool IsSpecificUserManager
        {
            get
            {
                return Type == FilterType.User && CurrentSelections.Where(w => w.Value.ToString() == "Manager").Any();
            }
        }

        public bool IsSpecificOrganisation => Type == FilterType.Organisation && CurrentSelections.Any(w => w.Value == "Organisation");

        public FilterType Type { get; set; }

        public List<Option> Options { get; set; } = new List<Option>();

        public class Option
        {
            public Option(string key, string value, string icon = null) { Key = key; Value = value; Icon = icon; }
            public Option(string key, string value) { Key = key; Value = value; }
            public Option() { }
            public string Key { get; set; }
            public string Value { get; set; }
            public string Icon { get; set; }
        }

        public bool IsNumberFilter
        {
            get
            {
                switch (Type)
                {
                    case FilterType.Long:
                        return true;
                    case FilterType.Double:
                        return true;
                    case FilterType.Float:
                        return true;
                    case FilterType.Currency:
                        return true;
                    case FilterType.Decimal:
                        return true;
                    case FilterType.Int:
                        return true;
                }
                return false;
            }
        }

        public List<ListItem> UserOptionsList { get; set; }

        //User
        public object UserFilter { get; set; }

        //Organisation
        public object OrganisationFilter { get; set; }

        //DateTime
        public DateTime? Before { get; set; }
        public DateTime? After { get; set; }
        public DateTime? Date { get; set; }

        //Int
        public int? LessThanInt { get; set; }
        public int? MoreThanInt { get; set; }
        public int? EqualToInt { get; set; }

        //Long
        public long? LessThanLong { get; set; }
        public long? MoreThanLong { get; set; }
        public long? EqualToLong { get; set; }

        //Double
        public double? LessThanDouble { get; set; }
        public double? MoreThanDouble { get; set; }
        public double? EqualToDouble { get; set; }

        //Decimal
        public decimal? LessThanDecimal { get; set; }
        public decimal? MoreThanDecimal { get; set; }
        public decimal? EqualToDecimal { get; set; }

        //Float
        public float? LessThanFloat { get; set; }
        public float? MoreThanFloat { get; set; }
        public float? EqualToFloat { get; set; }

        //Currency
        public decimal? LessThanCurrency { get; set; }
        public decimal? MoreThanCurrency { get; set; }
        public decimal? EqualToCurrency { get; set; }

        public void ClearSelections()
        {
            CurrentSelections.Clear();
            Before = null;
            After = null;
            Date = null;
        }
    }
}
