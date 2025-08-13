using MoltenCore.Attributes;
using MoltenCore.Constants;
using System;
using MoltenCore.Constants.Enums;
using System.ComponentModel.DataAnnotations;

namespace MoltenCore.Data.SQL.Entities.System
{
    [TypeMeta(
        App = "System", 
        AutoNav = AutoNav.None,
        Name = "Audit Log", 
        Description ="Used to track the changes of objects as they are saved to the database.", 
        Plural = "Audit Logs", 
        AuditTrail =false,
        Icon = "fad fa-qrcode")
    ]
    public class AdditionalReference : BaseEntity
    {
        public AdditionalReference() : base()
        {

        }

        [PropMeta(ShowOnTable = true), MaxLength(200), Indexable]
        public string Reference { get; set; }

        [PropMeta(ShowOnTable = true), MaxLength(400), Indexable]
        public string ModelType { get; set; }

        [PropMeta(ShowOnTable = true), Indexable]
        public Guid ModelId { get; set; }
    }
}
