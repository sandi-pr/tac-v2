using MoltenCore.Attributes;
using System;
using MoltenCore.Constants.Enums;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MoltenCore.Data.SQL.Entities.Owned;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
  App = "System",
  AutoNav = AutoNav.None,
  Name = "Organisation",
  Description = "Each tenant can specify multiple organisations that use the system.",
  Plural = "Organisations",
            AuditTrail = false,
        ShowInfoPanel =false,
  Icon = "fad fa-sitemap")]
    public class Organisation : BaseEntity
    {
        [PropMeta(Group = "General Info", ShowOnTable = true, ShowOnCreate = true, ShowOnEdit = true), MaxLength(100)]
        public string Name { get; set; }
        public virtual List<DBUser> Users { get; set; }

    }
}
