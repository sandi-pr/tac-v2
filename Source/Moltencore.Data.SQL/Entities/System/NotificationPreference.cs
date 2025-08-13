using MoltenCore.Attributes;
using System;
using MoltenCore.Constants.Enums;
using System.ComponentModel.DataAnnotations;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
    App = "System",
    AutoNav =  AutoNav.Listing,
    Name = "Like",
    Description = "All objects can participate in the Like system.",
    Plural = "Likes",
            AuditTrail = false,
    Icon = "fad fa-thumbs-up")]
    public class NotificationPreference : BaseEntity
    {
        public Guid ModelId { get; set; }

        [MaxLength(100)]
        public string ModelType { get; set; }
        public bool On { get; set; }
    }
}
