using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text;
using MoltenCore.Attributes;
using MoltenCore.Data.SQL.Entities.Owned;
using Org.BouncyCastle.Crypto.Tls;

namespace MoltenCore.Data.SQL.Entities.Dynamic
{
    [TypeMeta(App = "Dynamic Entities", AutoNav = Constants.Enums.AutoNav.None, Name = "Dynamic Entity Property", Plural = "Dynamic Entity Properties")]
    public class DynamicEntityProperty : BaseEntity
    {
        public virtual DynamicPropertyDefinition Property { get; set; }
        public virtual DynamicEntity Entity { get; set; }

        public string StringValue { get; set; }

        [DataType(DataType.EmailAddress), MaxLength(400)]
        public string EmailValue { get; set; }

        [DataType(DataType.MultilineText)]
        public string MultilineStringValue { get; set; }

        [DataType(DataType.Url), MaxLength(400)]
        public string WebAddressValue { get; set; }
        [DataType(DataType.PhoneNumber)]
        public string PhoneValue { get; set; }

        [Tags]
        public string TagsValue { get; set; }
        public int? IntValue { get; set; }

        [Percent]
        public int? PercentValue { get; set; }

        public double? DoubleValue { get; set; }
        public decimal? DecimalValue { get; set; }

        [DataType(DataType.Currency)]
        public decimal? CurrencyValue { get; set; }
        public long? LongValue { get; set; }
        public float? FloatValue { get; set; }
        public DateTime? DateTimeValue { get; set; }

        [DataType(DataType.Time)]
        public DateTime? TimeValue { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateValue { get; set; }

        public TimeSpan? TimeSpanValue { get; set; }

        [BoolStyle( BoolStyle.Styles.YesNo)]
        public bool? BoolValue { get; set; }

        public GeoLocation GeoLocationValue { get; set; }

        public T GetPropertyValue<T>()
        {
            var prop = GetProperty();
            return (T)prop.GetValue(this);
        }
        public void SetPropertyValue<T>(object value)
        {
            var prop = GetProperty();
            prop.SetValue(this, value);
        }

        public PropertyInfo GetProperty()
        {
            switch (Property.Type)
            {
                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Text:
                    return this.GetType().GetProperty(nameof(StringValue));


                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.MultlineText:
                    return this.GetType().GetProperty(nameof(MultilineStringValue));


                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Number:
                    return this.GetType().GetProperty(nameof(IntValue));


                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Boolean:
                    return this.GetType().GetProperty(nameof(BoolValue));


                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Decimal:
                    return this.GetType().GetProperty(nameof(DecimalValue));


                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.LongNumber:
                    return this.GetType().GetProperty(nameof(LongValue));


                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.DateTime:
                    return this.GetType().GetProperty(nameof(DateTimeValue));


                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.TimeSpan:
                    return this.GetType().GetProperty(nameof(TimeSpanValue));


                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.EmailAddress:
                    return this.GetType().GetProperty(nameof(EmailValue));


                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Tags:
                    return this.GetType().GetProperty(nameof(TagsValue));


                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.MapLocation:
                    return this.GetType().GetProperty(nameof(GeoLocationValue));


                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Date:
                    return this.GetType().GetProperty(nameof(DateValue));


                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Time:
                    return this.GetType().GetProperty(nameof(TimeValue));


                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Currency:
                    return this.GetType().GetProperty(nameof(CurrencyValue));


                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Percentage:
                    return this.GetType().GetProperty(nameof(PercentValue));


                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.PhoneNumber:
                    return this.GetType().GetProperty(nameof(PhoneValue));


                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.WebsiteAddress:
                    return this.GetType().GetProperty(nameof(WebAddressValue));


                case MoltenCore.Data.SQL.Entities.Dynamic.DynamicPropertyTypes.Dictionary:
                    break;
            }
            return null;
        }
    }
}
