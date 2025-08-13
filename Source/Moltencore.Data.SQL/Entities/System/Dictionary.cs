using MoltenCore.Attributes;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MoltenCore.Constants.Enums;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
App = "System",
AutoNav = AutoNav.None,
Name = "Dictionary",
Description = "Allows for drynamic creation of enum like properties which can be expanded at runtime.",
Plural = "Dictionary",
Icon = "fad fa-book",
        AdminType =true,
        AuditTrail = false,
        DefaultListingDisplayMode = ListingViewDisplayMode.Grid,
         ShowInfoPanel = false)]
    public class Dictionary : BaseEntity
    {
        public Dictionary() : base()
        {

        }

        [Required]
        [PropMeta(ShowOnCreate =true,ShowOnEdit =true, ShowOnTable =true), MaxLength(400)]
        public string Name { get; set; }


        public class ReadOnlyAfterCreated : IConditionalReadOnly
        {
            public bool IsReadOnly(object session, object context)
            {
                if((context as Dictionary).Ref > 0)
                {
                    return true;
                }
                return false;
            }
        }

        [Required]
        [ConditionalReadOnly(typeof(ReadOnlyAfterCreated))]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true), MaxLength(400)]
        public string Key { get; set; }

        [Icon]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true, ShowOnTable = true)]
        public string Icon { get; set; }


        [DataType(DataType.MultilineText)]
        [PropMeta(ShowOnCreate = true, ShowOnEdit = true), MaxLength(400)]
        public string Description { get; set; }
        public virtual IEnumerable<DictionaryItem> Members { get; set; }

        public virtual Dictionary Parent { get; set; }
        public virtual List<Dictionary> SubDictionaries { get; set; }


        public bool SystemGenerated { get; set; }
    }
}
