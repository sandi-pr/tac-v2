using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using MoltenCore.Constants.Enums;
namespace MoltenCore.Data.SQL.Entities.System.DataStore
{
    [TypeMeta(AutoNav = AutoNav.None, Icon = "fad fa-circle-notch", Name = "Stored Value", Plural ="Stored Values", AuditTrail = false)]
    public class DataStoreValue : BaseEntity
    {
        [Indexable,Required, PropMeta(ShowOnTable = true), MaxLength(100)]
        public string Name { get; set; }

        [Indexable, PropMeta(ShowOnTable = true)]
        public Types Type { get; set; }


        [MaxLength(9999)]
        public string StringVal { get; set; }

        public string JsonVal { get; set; }

        [Indexable]
        public bool BoolVal { get; set; }

        [Indexable]
        public Decimal DecimalVal { get; set; }

        [Indexable]
        public long LongVal { get; set; }

        [Indexable]
        public int IntVal { get; set; }

        [Indexable]
        public DateTime DateTimeVal { get; set; }

        [Indexable]
        public TimeSpan TimeSpanVal { get; set; }


        [Indexable]
        public double DoubleVal { get; set; }

        public virtual DataStoreEntity Entity { get; set; }
        public virtual DataStoreValue Parent { get; set; }
        public virtual List<DataStoreValue> Values { get; set; } = new List<DataStoreValue>();


        [MaxLength(200)]
        public string AssemblyType { get; set; }


        [PropMeta(ShowOnTable = true)]
        public string Value
        {
            get
            {
                switch (Type)
                {
                    case Types.String:
                        return StringVal ?? "null";
                    case Types.Bool:
                        return BoolVal.ToString();
                    case Types.Decimal:
                        return DecimalVal.ToString();
                    case Types.DateTime:
                        return DateTimeVal.ToString("dd/MM/yyyy @ HH:mm:ss");
                    case Types.Long:
                        return LongVal.ToString();
                    case Types.Json:
                        return "JSON Object";
                    case Types.Int:
                        return IntVal.ToString();
                    case Types.Object:
                        return "Object";
                    case Types.Array:
                        return "Array[" + (Values?.Count.ToString() ?? "") + "]";
                }
                return "Unknown Value";
            }
        }


        public enum Types
        {
            String,
            Bool,
            Decimal,
            DateTime,
            Long,
            Json,
            Int,
            Object,
            Array,
            Enum,
            Double,
            TimeSpan
        }
    }
}
