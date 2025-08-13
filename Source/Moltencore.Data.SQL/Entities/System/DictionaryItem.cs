using MoltenCore.Attributes;
using System;
using System.ComponentModel.DataAnnotations;
using MoltenCore.Constants.Enums;

using MoltenCore.Constants.Enums;
using System.Reflection;
using System.Collections.Generic;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
        App = "System",
        AutoNav = AutoNav.None,
        ModalFormSize = SizeType.Small,
        Name = "Dictionary Item",
        Description = "Holds information about a single dictionary entry.",
        Plural = "Dictionary Items",
        Icon = "fad fa-circle",
        ShowInfoPanel = false,
        DisableDetailsPage = false)]
    public class DictionaryItem : BaseEntity
    {
        public DictionaryItem() : base()
        {

        }
        [Required]
        [PropMeta(Group = "Item Details", ShowOnCreate = true, ShowOnEdit = true, ShowOnTable =true), MaxLength(400)]
        public string Name { get; set; }



        [Required]
        [PropMeta(Group = "Item Details", ShowOnCreate = false, ShowOnEdit = false, ShowOnTable = false), MaxLength(400)]
        [ConditionalReadOnly(typeof(ReadOnlyAfterCreated))]
        public string Value { get; set; }

        [Icon]
        [PropMeta(Group = "Item Details", ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true), MaxLength(40)]
        public string Icon { get; set; }

        [Color( Basic = true)]
        [PropMeta(Group = "Advanced", ShowOnCreate = false, ShowOnEdit = false, ShowOnTable = false), MaxLength(40)]
        public string Color { get; set; }
        public virtual Dictionary Dictionary { get; set; }
        public bool SystemGenerated { get; set; }
        public class ReadOnlyAfterCreated : IConditionalReadOnly
        {
            public bool IsReadOnly(object session, object context)
            {
                if ((context as DictionaryItem).Ref > 0)
                {
                    return true;
                }
                return false;
            }
        }

        public void OnPropertyChanged(PropertyInfo prop, object session)
        {
            if(!String.IsNullOrEmpty(Name) && String.IsNullOrEmpty(Value))
            {
                Value = Name;
            }
        }

        public virtual DictionaryItem Group { get; set; }
        public virtual List<DictionaryItem> Members { get; set; }
    }
}
