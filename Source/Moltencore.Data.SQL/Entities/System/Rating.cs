using MoltenCore.Attributes;
using System;
using MoltenCore.Constants.Enums;
namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
  App = "System",
  AutoNav = AutoNav.Listing,
  Name = "Rating",
  Description = "All objects can participate in the Rating system.",
  Plural = "Ratings",
            AuditTrail = false,
  Icon = "fad fa-star")]
    public class Rating : BaseEntity
    {
        public int Value { get; set; }
        public Guid ModelId { get; set; }
        public string ModelType { get; set; }
    }
}
