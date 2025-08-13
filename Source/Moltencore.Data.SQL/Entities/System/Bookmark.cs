using MoltenCore.Attributes;
using System;
using MoltenCore.Constants.Enums;
namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
App = "System",
AutoNav = AutoNav.Listing,
Name = "Bookmark",
        AuditTrail = false,
Description = "All objects can participate in the Bookmark system.",
Plural = "Bookmarks",
Icon = "fad fa-bookmark")]
    public class Bookmark : BaseEntity
    {
        public Guid ModelId { get; set; }
        public string ModelType { get; set; }
    }
}
