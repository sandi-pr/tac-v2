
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
Name = "Dictionary Item",
Description = "Holds information about a single dictionary entry.",
Plural = "Dictionary Items",
Icon = "fad fa-circle",
         ShowInfoPanel = false,
        DisableDetailsPage = true)]
    public class DictionaryItemLinkItem : BaseEntity
    {
        public DictionaryItemLinkItem() : base()
        {

        }

        public virtual DictionaryMultiItemLinkContainer Container { get; set; }
    }
}
