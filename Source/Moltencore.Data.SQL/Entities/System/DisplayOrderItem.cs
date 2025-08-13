using MoltenCore.Attributes;
using System;
using MoltenCore.Constants.Enums;
using Microsoft.EntityFrameworkCore;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
App = "System",
AutoNav = AutoNav.Listing,
        AuditTrail = false,
Description = "Used to track display orders of various items.",
Icon = "fad fa-sort")]
    [Index(nameof(ContextName))]
    public class DisplayOrderItem : BaseEntity
    {
        public Guid ModelId { get; set; }
        public int Index { get; set; }
        public string ContextName { get; set; }
    }
}
