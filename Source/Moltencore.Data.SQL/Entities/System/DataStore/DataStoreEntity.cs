using MoltenCore.Attributes;
using System;
using System.Collections.Generic;
using System.Text;
using MoltenCore.Constants.Enums;
using System.ComponentModel.DataAnnotations;

namespace MoltenCore.Data.SQL.Entities.System.DataStore
{
    [TypeMeta(AutoNav = AutoNav.None, Icon = "fad fa-circle",AdminType =true, Name = "Data Store", Plural = "Stored Items")]
    public class DataStoreEntity : BaseEntity
    {
        [PropMeta(ShowOnTable = true), MaxLength(400)]
        public string Name { get; set; }
        [PropMeta(ShowOnTable = true), MaxLength(400)]
        public string Group { get; set; }

        [Indexable, MaxLength(300)]
        public string AssemblyQualifiedType { get; set; }

        [PropMeta(ShowOnTable = true), MaxLength(100)]
        public string AttachedId { get; set; }
        [PropMeta(ShowOnTable = true), MaxLength(100)]
        public string AttachedType { get; set; }

        public virtual DataStoreEntity Parent { get; set; }
        public virtual IList<DataStoreValue> Values { get; set; } = new List<DataStoreValue>();
        public virtual IList<DataStoreEntity> Children { get; set; } = new List<DataStoreEntity>();
        [MaxLength(20000)]
        public string DataStoreValue { get; set; }
    }
}
